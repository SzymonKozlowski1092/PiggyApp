using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.ThreadsMembers.Dtos.Responses;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.ThreadsMembers.Queries.GetThreadMember
{
    internal sealed class GetThreadMemberQueryHandler(
        IUserContext userContext,
        IThreadRepository threadRepository,
        IThreadAuthorizationService threadAuthorizationService,
        IMapper mapper,
        ILogger<GetThreadMemberQueryHandler> logger) 
        : IRequestHandler<GetThreadMemberQuery, ApplicationResult<ThreadMemberResponseDto>>
    {
        public async Task<ApplicationResult<ThreadMemberResponseDto>> Handle(
            GetThreadMemberQuery request, CancellationToken ct)
        {
            logger.LogInformation("Handling {query}", nameof(GetThreadMemberQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
                return Failure(new Unauthorized("User is not authenticated"));

            var thread = await threadRepository.GetByIdAsync(request.ThreadId, ct);
            if (thread is null)
                return Failure(new NotFound("Thread not found"));
            
            var authorizationResult = await threadAuthorizationService
                .RequireMembershipAsync(request.ThreadId, request.ProfileId, ct);
            if (!authorizationResult.IsSuccess)
                return Failure(authorizationResult.Error!);

            var member = thread.Members.FirstOrDefault(m => m.ProfileId == request.ProfileId);
            if (member is null)
                return Failure(new NotFound(
                    $"User with id: {request.ProfileId} is not member of thread: {request.ThreadId}"));

            logger.LogInformation("Thread member found successfully.");

            return ApplicationResult<ThreadMemberResponseDto>.Success(
                mapper.Map<ThreadMemberResponseDto>(member));
        }

        private ApplicationResult<ThreadMemberResponseDto> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "======================================================" +
                "|FAILED OPERATION: {query}|" +
                "|REASON: {title}|" +
                "DESCRIPTION: {description}", 
                nameof(GetThreadMemberQuery), error.Name, error.Message);

            return ApplicationResult<ThreadMemberResponseDto>.Failure(error);
        }
    }
}
