using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Application.ThreadsMembers.Dtos.Responses;
using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;
using DomainThread = PiggyApp.Threads.Domain.Entities.Thread;

namespace PiggyApp.Threads.Application.Threads.Queries.GetThreadById
{
    internal sealed class GetThreadByIdQueryHandler(
        IThreadRepository threadRepository,
        IThreadAuthorizationService threadAuthorizationService,
        IUserContext userContext,
        IMapper mapper,
        ILogger<GetThreadByIdQueryHandler> logger)
        : IRequestHandler<GetThreadByIdQuery, ApplicationResult<ThreadDetailsResponseDto>>
    {
        public async Task<ApplicationResult<ThreadDetailsResponseDto>> Handle(
            GetThreadByIdQuery request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Handling {QueryName} for thread {ThreadId}",
                nameof(GetThreadByIdQuery),
                request.ThreadId);

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning(
                    "Unauthorized attempt to get thread {ThreadId}",
                    request.ThreadId);
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(
                    new Unauthorized("User must be authenticated to get a thread."));
            }

            var userId = userContext.UserId.Value;
            var authorizationResult = await threadAuthorizationService.RequireMembershipAsync(
                request.ThreadId,
                userId,
                cancellationToken);
            if (authorizationResult.IsFailure)
            {
                logger.LogWarning(
                    "User {UserId} is not authorized to get thread {ThreadId}",
                    userId,
                    request.ThreadId);
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(
                    authorizationResult.Error!);
            }

            var thread = await threadRepository.GetByIdWithMembersAsync(
                request.ThreadId,
                cancellationToken);
            if (thread is null)
            {
                logger.LogInformation("Thread {ThreadId} was not found", request.ThreadId);
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(
                    new NotFound($"Thread with ID {request.ThreadId} was not found."));
            }

            var name = GetThreadName(thread, userId);
            if (name is null)
            {
                logger.LogError(
                    "Could not determine the name of thread {ThreadId} for user {UserId}",
                    thread.Id,
                    userId);
                return ApplicationResult<ThreadDetailsResponseDto>.Failure(
                    new InternalServerError("Thread name could not be determined."));
            }

            return ApplicationResult<ThreadDetailsResponseDto>.Success(
                new ThreadDetailsResponseDto(
                    thread.Id,
                    name,
                    thread.CurrencyCode.Value,
                    mapper.Map<ThreadTypeResponsePreviewDto>(thread.ThreadType),
                    thread.UpdatedAt,
                    mapper.Map<List<ThreadMemberResponseDto>>(thread.Members)));
        }

        private static string? GetThreadName(DomainThread thread, Guid userId)
        {
            if (thread is GroupThread group)
            {
                return group.Name.Value;
            }

            if (thread is ContactThread contact)
            {
                var otherMemberResult = contact.GetOtherMember(userId);
                return otherMemberResult.IsSuccess
                    ? otherMemberResult.Value!.DisplayName.Value
                    : null;
            }

            return null;
        }
    }
}
