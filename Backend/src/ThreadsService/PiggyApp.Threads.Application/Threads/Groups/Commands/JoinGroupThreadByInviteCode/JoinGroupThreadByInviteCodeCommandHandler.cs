using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.Abstractions.Services.GrpcClients;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.JoinGroupThreadByInviteCode
{
    internal sealed class JoinGroupThreadByInviteCodeCommandHandler(
        IInviteCodeRepository inviteCodeRepository,
        IGroupThreadRepository groupThreadRepository,
        IUnitOfWork unitOfWork,
        IUserContext userContext,
        IProfileService profileService,
        IDateTimeProvider dateTimeProvider,
        ILogger<JoinGroupThreadByInviteCodeCommandHandler> logger) : IRequestHandler<JoinGroupThreadByInviteCodeCommand, ApplicationResult>
    {
        public async Task<ApplicationResult> Handle(
            JoinGroupThreadByInviteCodeCommand request,
            CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
            {
                return ApplicationResult.Failure(
                    new Unauthorized("User must be authenticated to join a group thread."));
            }

            var profileResult = await profileService.GetProfileByUserId(
                userContext.UserId.Value.ToString("N"),
                cancellationToken);
            if (profileResult.IsFailure)
            {
                return ApplicationResult.Failure(profileResult.Error!);
            }

            var codeResult = InviteCodeValue.Create(request.InviteCode);
            if (codeResult.IsFailure)
            {
                return codeResult.ToFailureApplicationResult();
            }

            var inviteCode = await inviteCodeRepository.GetByCodeAsync(codeResult.Value!, cancellationToken);
            if (inviteCode is null)
            {
                return ApplicationResult.Failure(new NotFound($"Invite code '{request.InviteCode}' was not found."));
            }

            if (inviteCode.ThreadTypeId != ThreadTypeConstants.GroupId)
            {
                return ApplicationResult.Failure(new UnprocessableEntity("Invite code is not a group invite code."));
            }

            var canBeUsedResult = inviteCode.CanBeUsed(dateTimeProvider.UtcNow);
            if (canBeUsedResult.IsFailure)
            {
                return ApplicationResult.Failure(new Gone("Invite code has expired or is no longer active."));
            }

            if (!inviteCode.GroupThreadId.HasValue)
            {
                logger.LogError("Group invite code {Code} has no target group thread", inviteCode.Code.Value);
                return ApplicationResult.Failure(new InternalServerError("Invite code target does not exist."));
            }

            var groupThread = await groupThreadRepository.GetByIdWithMembersAsync(
                inviteCode.GroupThreadId.Value,
                cancellationToken);
            if (groupThread is null)
            {
                return ApplicationResult.Failure(new InternalServerError("Invite code target does not exist."));
            }

            var addMemberResult = groupThread.AddMember(
                profileResult.Data!.Username,
                GroupThreadMemberRoleConstants.MemberId,
                profileResult.Data.UserId,
                dateTimeProvider.UtcNow);
            if (addMemberResult.IsFailure)
            {
                return addMemberResult.ToFailureApplicationResult();
            }

            var useResult = inviteCode.Use(dateTimeProvider.UtcNow);
            if (useResult.IsFailure)
            {
                return useResult.ToFailureApplicationResult();
            }

            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (PersistenceConcurrencyException)
            {
                return ApplicationResult.Failure(new Conflict("Invite code was changed. Please try again."));
            }

            return ApplicationResult.Success();
        }
    }
}
