using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public sealed class ThreadMember
    {
        public Guid Id { get; private set; }

        public ThreadMemberDisplayName DisplayName { get; private set; } = null!;

        public DateTimeOffset JoinedAt { get; private set; }
        public DateTimeOffset? LeftAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        public Guid? ProfileId { get; private set; }

        public int RoleId { get; private set; }
        public ThreadMemberRole Role { get; private set; } = null!;

        public Guid ThreadId { get; private set; }

        public bool IsActive() => !DeletedAt.HasValue;
        public bool IsPlaceholder() => !ProfileId.HasValue && !LeftAt.HasValue && IsActive();

        private ThreadMember() { }

        private ThreadMember(
            ThreadMemberDisplayName displayName,
            DateTimeOffset joinedAt,
            int roleId,
            Guid threadId,
            Guid? profileId)
        {
            Id = Guid.NewGuid();
            DisplayName = displayName;
            JoinedAt = joinedAt;
            RoleId = roleId;
            ThreadId = threadId;
            ProfileId = profileId;
        }

        internal static DomainResult<ThreadMember> Create(
            string displayName,
            int roleId,
            Guid threadId,
            Guid? profileId = null,
            DateTimeOffset? joinedAt = null)
        {
            if (threadId == Guid.Empty)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.ThreadIdRequired());
            }

            if (roleId < 1)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.RoleIdRequired());
            }

            if (profileId == Guid.Empty)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.ProfileIdCannotBeEmpty());
            }

            var displayNameResult = ThreadMemberDisplayName.Create(displayName);
            if (displayNameResult.IsFailure)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.DisplayNameValidationError(displayNameResult.Error!));
            }

            return DomainResult<ThreadMember>.Success(
                new ThreadMember(
                    displayNameResult.Value!,
                    joinedAt ?? DateTimeOffset.UtcNow,
                    roleId,
                    threadId,
                    profileId));
        }

        public DomainResult<ThreadMember> ChangeDisplayName(
            string displayName,
            bool hasCustomDisplayName = true)
        {
            if (!IsActive())
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.DeletedMemberCannotBeModified());
            }

            var displayNameResult = ThreadMemberDisplayName.Create(displayName);
            if (displayNameResult.IsFailure)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.DisplayNameValidationError(displayNameResult.Error!));
            }

            DisplayName = displayNameResult.Value!;

            return DomainResult<ThreadMember>.Success(this);
        }

        public DomainResult<ThreadMember> ChangeRole(int roleId)
        {
            if (!IsActive())
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.DeletedMemberCannotBeModified());
            }

            if (roleId < 1)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.RoleIdRequired());
            }

            RoleId = roleId;

            return DomainResult<ThreadMember>.Success(this);
        }

        public DomainResult<ThreadMember> AssignProfile(Guid profileId)
        {
            if (!IsActive())
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.DeletedMemberCannotBeModified());
            }

            if (profileId == Guid.Empty)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.ProfileIdCannotBeEmpty());
            }

            if (ProfileId.HasValue)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.ProfileAlreadyAssigned());
            }

            ProfileId = profileId;
            LeftAt = null;

            return DomainResult<ThreadMember>.Success(this);
        }

        public DomainResult<ThreadMember> Leave(DateTimeOffset? leftAt = null)
        {
            if (!IsActive())
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.DeletedMemberCannotBeModified());
            }

            if (IsPlaceholder())
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.ProfileIdRequiredToLeave());
            }

            var leaveTime = leftAt ?? DateTimeOffset.UtcNow;
            if (leaveTime < JoinedAt)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.LeftAtCannotBeBeforeJoinedAt());
            }

            LeftAt = leaveTime;
            ProfileId = null;

            return DomainResult<ThreadMember>.Success(this);
        }

        public DomainResult<ThreadMember> Rejoin(Guid profileId, DateTimeOffset? joinedAt = null)
        {
            if (!IsActive())
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.DeletedMemberCannotBeModified());
            }

            if (!LeftAt.HasValue)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.MemberHasNotLeft());
            }

            if (profileId == Guid.Empty)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.ProfileIdCannotBeEmpty());
            }

            var rejoinTime = joinedAt ?? DateTimeOffset.UtcNow;
            if (rejoinTime < LeftAt.Value)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.JoinedAtCannotBeBeforeLeftAt());
            }

            JoinedAt = rejoinTime;
            LeftAt = null;
            ProfileId = profileId;

            return DomainResult<ThreadMember>.Success(this);
        }

        internal DomainResult<ThreadMember> Delete(DateTimeOffset? deletedAt = null)
        {
            if (!IsActive())
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.AlreadyDeleted());
            }

            var deletionTime = deletedAt ?? DateTimeOffset.UtcNow;
            if (deletionTime < JoinedAt)
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.DeletedAtCannotBeBeforeJoinedAt());
            }

            DeletedAt = deletionTime;

            return DomainResult<ThreadMember>.Success(this);
        }

        public DomainResult<ThreadMember> Restore()
        {
            if (IsActive())
            {
                return DomainResult<ThreadMember>.Failure(
                    DomainErrors.ThreadMember.AlreadyActive());
            }

            DeletedAt = null;

            return DomainResult<ThreadMember>.Success(this);
        }
    }
}
