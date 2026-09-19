using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Common;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;
using DomainThread = PiggyApp.Threads.Domain.Entities.Thread;

namespace PiggyApp.Threads.Application.Threads.Queries.GetPagedUserThreads
{
    internal sealed class GetPagedUserThreadsQueryHandler(
        IThreadRepository threadRepository,
        IUserContext userContext,
        IMapper mapper,
        ILogger<GetPagedUserThreadsQueryHandler> logger)
        : IRequestHandler<GetPagedUserThreadsQuery, ApplicationResult<PagedResult<ThreadPreviewResponseDto>>>
    {
        public async Task<ApplicationResult<PagedResult<ThreadPreviewResponseDto>>> Handle(
            GetPagedUserThreadsQuery request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {QueryName}", nameof(GetPagedUserThreadsQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Unauthorized attempt to get user threads");
                return ApplicationResult<PagedResult<ThreadPreviewResponseDto>>.Failure(
                    new Unauthorized("User must be authenticated to get threads."));
            }

            var userId = userContext.UserId.Value;
            var (threads, totalCount) = await threadRepository.GetAllUserMatchingAsync(
                userId,
                request.SearchPhrase,
                request.PageSize,
                request.PageNumber,
                request.ThreadType,
                cancellationToken);

            var threadDtos = new List<ThreadPreviewResponseDto>();
            foreach (var thread in threads)
            {
                var name = GetThreadName(thread, userId);
                if (name is null)
                {
                    logger.LogError(
                        "Could not determine the name of thread {ThreadId} for user {UserId}",
                        thread.Id,
                        userId);
                    return ApplicationResult<PagedResult<ThreadPreviewResponseDto>>.Failure(
                        new InternalServerError("Thread name could not be determined."));
                }

                threadDtos.Add(new ThreadPreviewResponseDto(
                    thread.Id,
                    name,
                    thread.CurrencyCode.Value,
                    mapper.Map<ThreadTypeResponsePreviewDto>(thread.ThreadType),
                    thread.UpdatedAt));
            }

            return ApplicationResult<PagedResult<ThreadPreviewResponseDto>>.Success(
                new PagedResult<ThreadPreviewResponseDto>(
                    threadDtos,
                    totalCount,
                    request.PageSize,
                    request.PageNumber));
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
