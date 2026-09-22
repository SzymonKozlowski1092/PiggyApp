using PiggyApp.Backend.Integrations.UserProfileService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;

namespace PiggyApp.Threads.Application.InviteCodes.UseInviteCode.Strategies
{
    internal sealed class GroupInviteCodeUsageStrategy(
        IUnitOfWork unitOfWork,
        IGroupThreadRepository groupThreadRepository,
        IProfileService profileService)
        : InviteCodeUsageStrategy(unitOfWork)
    {
        public override ThreadTypeFilter SupportedThreadType => ThreadTypeFilter.Group;

        public override async Task<ApplicationResult> UseAsync(
            InviteCode inviteCode,
            Guid profileId,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            if (!inviteCode.ThreadId.HasValue)
            {
                return ApplicationResult.Failure(
                    new InternalServerError("Group invite code has no target thread."));
            }

            var group = await groupThreadRepository.GetByIdWithMembersAsync(
                inviteCode.ThreadId.Value,
                cancellationToken);
            if (group is null)
            {
                return ApplicationResult.Failure(
                    new Gone("The group targeted by this invite code no longer exists."));
            }

            if (group.Members.Any(member =>
                    member.ProfileId == profileId &&
                    member.LeftAt == null &&
                    member.DeletedAt == null))
            {
                return ApplicationResult.Failure(
                    new Conflict("User is already a member of this group."));
            }

            var profileResult = await profileService.GetProfileByUserIdAsync(
                profileId.ToString("N"),
                cancellationToken);
            if (profileResult.IsFailure)
            {
                return ApplicationResult.Failure(profileResult.Error!);
            }

            var addMemberResult = group.AddMember(
                profileResult.Data!.Username,
                ThreadMemberRoleConstants.MemberId,
                profileId,
                now);
            if (addMemberResult.IsFailure)
            {
                return addMemberResult.ToFailureApplicationResult();
            }

            return await UseAndPersistAsync(inviteCode, now, cancellationToken);
        }
    }
}
