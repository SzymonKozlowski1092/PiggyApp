using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.Queries.GetActiveGroupInviteCode
{
    internal sealed class GetActiveGroupInviteCodeQueryHandler(
        IInviteCodeRepository inviteCodeRepository,
        IGroupThreadAuthorizationService groupThreadAuthorizationService,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        IMapper mapper,
        ILogger<GetActiveGroupInviteCodeQueryHandler> logger) : IRequestHandler<GetActiveGroupInviteCodeQuery, ApplicationResult<InviteCodeResponseDto>>
    {
        public async Task<ApplicationResult<InviteCodeResponseDto>> Handle(GetActiveGroupInviteCodeQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {QueryName}", nameof(GetActiveGroupInviteCodeQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning(
                    "Unauthorized attempt to get active invite code for group thread with ID {GroupThreadId}.",
                    request.GroupThreadId);

                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(new Unauthorized("User must be authenticated to get an active invite code."));
            }

            var authorizationResult = await groupThreadAuthorizationService.RequireAnyRoleAsync(
                request.GroupThreadId,
                userContext.UserId.Value,
                [GroupThreadMemberRoleConstants.OwnerId, GroupThreadMemberRoleConstants.AdminId],
                cancellationToken);
            if (authorizationResult.IsFailure)
            {
                logger.LogInformation("Forbidden attempt to get invite code for group thread {GroupThreadId}", request.GroupThreadId);
                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(authorizationResult.Error!);
            }

            var inviteCode = await inviteCodeRepository.GetActiveByGroupThreadIdAsync(request.GroupThreadId, cancellationToken, dateTimeProvider.UtcNow);
            if (inviteCode is null)
            {
                logger.LogInformation("Active invite code was not found for group thread {GroupThreadId}", request.GroupThreadId);
                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(new NotFound($"Active invite code was not found for group thread {request.GroupThreadId}."));
            }

            logger.LogInformation(
                "Found active invite code with ID {InviteCodeId} for group thread with ID {GroupThreadId}.",
                inviteCode.Id,
                request.GroupThreadId);

            return ApplicationResult<InviteCodeResponseDto>
                .Success(mapper.Map<InviteCodeResponseDto>(inviteCode));
        }
    }
}
