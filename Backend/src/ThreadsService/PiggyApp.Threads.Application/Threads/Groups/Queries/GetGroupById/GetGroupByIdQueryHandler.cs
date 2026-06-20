using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.Threads.Groups.Queries.GetGroupById
{
    public sealed class GetGroupByIdQueryHandler(
        IGroupThreadRepository groupRepository,
        IUserContext userContext,
        IGroupThreadAuthorizationService groupAuthorize,
        IMapper mapper,
        ILogger<GetGroupByIdQueryHandler> logger) : IRequestHandler<GetGroupByIdQuery, ApplicationResult<GroupThreadResponseDto>>
    {
        public async Task<ApplicationResult<GroupThreadResponseDto>> Handle(GetGroupByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {queryName}", nameof(GetGroupByIdQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning("Unauthorized attempt to get group: {threadId}", request.ThreadId);
                return ApplicationResult<GroupThreadResponseDto>
                    .Failure(new Unauthorized("You do not have permission to perform this operation"));
            }

            var authorizeResult = await groupAuthorize.RequireAnyRoleAsync(
                request.ThreadId,
                userContext.UserId.Value,
                [GroupThreadMemberRoleConstants.OwnerId, GroupThreadMemberRoleConstants.AdminId, GroupThreadMemberRoleConstants.MemberId],
                cancellationToken);
            if (authorizeResult.IsFailure)
            {
                logger.LogWarning("User with id: {profileId}, do not have permission to get this thread", userContext.UserId.Value);
                return ApplicationResult<GroupThreadResponseDto>
                    .Failure(new Forbidden("You do not have permission to perform this operation"));
            }

            var group = await groupRepository.GetByIdWithMembersAsync(request.ThreadId, cancellationToken);
            if (group is null)
            {
                logger.LogInformation("Not found group: {groupId}", request.ThreadId);
                return ApplicationResult<GroupThreadResponseDto>.Failure(new NotFound($"Not Found group with id: {request.ThreadId}"));
            }

            logger.LogInformation("Success {queryName}", nameof(GetGroupByIdQuery));

            return ApplicationResult<GroupThreadResponseDto>
                .Success(mapper.Map<GroupThreadResponseDto>(group));
        }
    }
}
