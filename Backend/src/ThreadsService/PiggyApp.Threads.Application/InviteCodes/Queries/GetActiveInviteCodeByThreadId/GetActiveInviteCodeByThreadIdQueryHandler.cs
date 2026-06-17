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

namespace PiggyApp.Threads.Application.InviteCodes.Queries.GetActiveInviteCodeByThreadId
{
    internal sealed class GetActiveInviteCodeByThreadIdQueryHandler(
        IInviteCodeRepository inviteCodeRepository,
        IThreadAuthorizationService threadAuthorizationService,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        IMapper mapper,
        ILogger<GetActiveInviteCodeByThreadIdQueryHandler> logger) : IRequestHandler<GetActiveInviteCodeByThreadIdQuery, ApplicationResult<InviteCodeResponseDto>>
    {
        public async Task<ApplicationResult<InviteCodeResponseDto>> Handle(GetActiveInviteCodeByThreadIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {command}", nameof(GetActiveInviteCodeByThreadIdQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning(
                    "Unauthorized attempt to get active invite code for thread with id {ThreadId}.",
                    request.ThreadId);

                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(new Unauthorized("User must be authenticated to get an active invite code."));
            }

            var authorizationResult = await threadAuthorizationService.RequireAnyRoleAsync(
                request.ThreadId,
                userContext.UserId.Value,
                [ThreadMemberRoleConstants.OwnerId, ThreadMemberRoleConstants.AdminId],
                cancellationToken);
            if (authorizationResult.IsFailure)
            {
                logger.LogInformation("Forbidden try to check invite code for thread: {threadId}", request.ThreadId);
                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(authorizationResult.Error!);
            }

            var inviteCode = await inviteCodeRepository.GetActiveByThreadIdAsync(request.ThreadId, cancellationToken, dateTimeProvider.UtcNow);
            if (inviteCode is null)
            {
                logger.LogInformation("Not found active invite code for thread: {threadId}", request.ThreadId);
                return ApplicationResult<InviteCodeResponseDto>
                    .Failure(new NotFound($"Not found active invite code for thread: {request.ThreadId}"));
            }

            logger.LogInformation(
                "Found active invite code with id {InviteCodeId} for thread with id {ThreadId}.",
                inviteCode.Id,
                request.ThreadId);

            return ApplicationResult<InviteCodeResponseDto>
                .Success(mapper.Map<InviteCodeResponseDto>(inviteCode));
        }
    }
}
