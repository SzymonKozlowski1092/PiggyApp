using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    /// <summary>
    /// Represents a member of a thread.
    /// A GroupThreadMember without a ProfileId set is understood as a mock user. It can later be replaced by a regular user.
    /// A set LeftAt does not mean that the GroupThreadMember is inactive. It means that the real user left the group and was turned into a mock user. A set DeletedAt means that the user is inactive/deleted.
    /// </summary>
    public sealed class GroupThreadMember
    {
        public Guid Id { get; private set; }

        public GroupThreadMemberDisplayName DisplayName { get; private set; } = null!;

        public DateTimeOffset JoinedAt { get; private set; }
        public DateTimeOffset? LeftAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        public Guid? ProfileId { get; private set; }

        public int RoleId { get; private set; }
        public GroupThreadMemberRole Role { get; private set; } = null!;

        public Guid GroupThreadId { get; private set; }

        public bool IsActive() => !DeletedAt.HasValue;
        public bool IsMock() => !ProfileId.HasValue && IsActive();

        private GroupThreadMember() { }

        private GroupThreadMember(
            GroupThreadMemberDisplayName displayName,
            DateTimeOffset joinedAt,
            int roleId,
            Guid groupThreadId,
            Guid? profileId)
        {
            Id = Guid.NewGuid();
            DisplayName = displayName;
            JoinedAt = joinedAt;
            RoleId = roleId;
            GroupThreadId = groupThreadId;
            ProfileId = profileId;
        }

        internal static DomainResult<GroupThreadMember> Create(
            string displayName,
            int roleId,
            Guid groupThreadId,
            Guid? profileId = null,
            DateTimeOffset? joinedAt = null)
        {
            if (groupThreadId == Guid.Empty)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.GroupThreadIdRequired());
            }

            if (roleId < 1)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.RoleIdRequired());
            }

            var displayNameResult = GroupThreadMemberDisplayName.Create(displayName);
            if (displayNameResult.IsFailure)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.DisplayNameValidationError(displayNameResult.Error!));
            }

            return DomainResult<GroupThreadMember>.Success(
                new GroupThreadMember(
                    displayNameResult.Value!,
                    joinedAt ?? DateTimeOffset.UtcNow,
                    roleId,
                    groupThreadId,
                    profileId));
        }

        public DomainResult<GroupThreadMember> ChangeDisplayName(string displayName)
        {
            if (!IsActive())
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.DeletedMemberCannotBeModified());
            }

            var displayNameResult = GroupThreadMemberDisplayName.Create(displayName);
            if (displayNameResult.IsFailure)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.DisplayNameValidationError(displayNameResult.Error!));
            }

            DisplayName = displayNameResult.Value!;

            return DomainResult<GroupThreadMember>.Success(this);
        }

        public DomainResult<GroupThreadMember> ChangeRole(int roleId)
        {
            if (!IsActive())
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.DeletedMemberCannotBeModified());
            }

            if (roleId < 1)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.RoleIdRequired());
            }

            RoleId = roleId;

            return DomainResult<GroupThreadMember>.Success(this);
        }

        public DomainResult<GroupThreadMember> AssignProfile(Guid profileId)
        {
            if (!IsActive())
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.DeletedMemberCannotBeModified());
            }

            if (profileId == Guid.Empty)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.ProfileIdCannotBeEmpty());
            }

            ProfileId = profileId;
            LeftAt = null;

            return DomainResult<GroupThreadMember>.Success(this);
        }

        public DomainResult<GroupThreadMember> Leave(DateTimeOffset? leftAt = null)
        {
            if (!IsActive())
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.DeletedMemberCannotBeModified());
            }

            if (IsMock())
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.ProfileIdRequiredToLeave());
            }

            var leaveTime = leftAt ?? DateTimeOffset.UtcNow;
            if (leaveTime < JoinedAt)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.LeftAtCannotBeBeforeJoinedAt());
            }

            LeftAt = leaveTime;
            ProfileId = null;

            return DomainResult<GroupThreadMember>.Success(this);
        }

        public DomainResult<GroupThreadMember> Rejoin(Guid profileId, DateTimeOffset? joinedAt = null)
        {
            if (!IsActive())
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.DeletedMemberCannotBeModified());
            }

            if (!LeftAt.HasValue)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.MemberHasNotLeft());
            }

            if (profileId == Guid.Empty)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.ProfileIdCannotBeEmpty());
            }

            var rejoinTime = joinedAt ?? DateTimeOffset.UtcNow;
            if (rejoinTime < LeftAt.Value)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.JoinedAtCannotBeBeforeLeftAt());
            }

            JoinedAt = rejoinTime;
            LeftAt = null;
            ProfileId = profileId;

            return DomainResult<GroupThreadMember>.Success(this);
        }

        internal DomainResult<GroupThreadMember> Delete(DateTimeOffset? deletedAt = null)
        {
            if (!IsActive())
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.AlreadyDeleted());
            }

            var deletionTime = deletedAt ?? DateTimeOffset.UtcNow;
            if (deletionTime < JoinedAt)
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.DeletedAtCannotBeBeforeJoinedAt());
            }

            DeletedAt = deletionTime;

            return DomainResult<GroupThreadMember>.Success(this);
        }

        public DomainResult<GroupThreadMember> Restore()
        {
            if (IsActive())
            {
                return DomainResult<GroupThreadMember>.Failure(
                    DomainErrors.GroupThreadMember.AlreadyActive());
            }

            DeletedAt = null;

            return DomainResult<GroupThreadMember>.Success(this);
        }
    }
}
