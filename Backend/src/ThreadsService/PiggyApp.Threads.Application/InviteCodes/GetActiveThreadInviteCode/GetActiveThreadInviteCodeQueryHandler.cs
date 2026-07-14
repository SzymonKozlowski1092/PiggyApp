using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.GetActiveThreadInviteCode
{
    internal sealed class GetActiveThreadInviteCodeQueryHandler(
        IThreadRepository threadRepository,
        IInviteCodeRepository inviteCodeRepository,
        IThreadAuthorizationService threadAuthorizationService,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        IMapper mapper,
        ILogger<GetActiveThreadInviteCodeQueryHandler> logger)
        : IRequestHandler<GetActiveThreadInviteCodeQuery, ApplicationResult<InviteCodeResponseDto>>
    {
        public async Task<ApplicationResult<InviteCodeResponseDto>> Handle(
            GetActiveThreadInviteCodeQuery request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Handling {QueryName} for thread {ThreadId}",
                nameof(GetActiveThreadInviteCodeQuery),
                request.ThreadId);

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                logger.LogWarning(
                    "Unauthorized attempt to get an active invite code for thread {ThreadId}",
                    request.ThreadId);
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new Unauthorized("User must be authenticated to get an invite code."));
            }

            var thread = await threadRepository.GetByIdAsync(
                request.ThreadId,
                cancellationToken);
            if (thread is null)
            {
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new NotFound($"Thread with ID {request.ThreadId} was not found."));
            }

            if (thread is not GroupThread)
            {
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new UnprocessableEntity("Invite codes for existing threads can only target groups."));
            }

            var authorizationResult = await threadAuthorizationService.RequireAnyRoleAsync(
                request.ThreadId,
                userContext.UserId.Value,
                [ThreadMemberRoleConstants.OwnerId, ThreadMemberRoleConstants.AdminId],
                cancellationToken);
            if (authorizationResult.IsFailure)
            {
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    authorizationResult.Error!);
            }

            var inviteCode = await inviteCodeRepository.GetActiveByThreadIdAsync(
                request.ThreadId,
                cancellationToken,
                dateTimeProvider.UtcNow);
            if (inviteCode is null)
            {
                return ApplicationResult<InviteCodeResponseDto>.Failure(
                    new NotFound($"Active invite code for thread {request.ThreadId} was not found."));
            }

            return ApplicationResult<InviteCodeResponseDto>.Success(
                mapper.Map<InviteCodeResponseDto>(inviteCode));
        }
    }
}
