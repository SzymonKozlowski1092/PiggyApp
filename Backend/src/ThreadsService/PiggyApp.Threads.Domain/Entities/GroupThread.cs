using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Errors;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public sealed class GroupThread : Thread
    {
        private readonly List<GroupThreadMember> _members = new();

        public GroupThreadName Name { get; private set; } = null!;
        public AvatarUrl? AvatarUrl { get; private set; }

        public IReadOnlyCollection<GroupThreadMember> Members => _members;

        private GroupThread() { }

        private GroupThread(
            GroupThreadName name,
            AvatarUrl? avatarUrl,
            CurrencyCode currencyCode,
            DateTimeOffset createdAt)
            : base(currencyCode, ThreadTypeConstants.GroupId, createdAt)
        {
            Name = name;
            AvatarUrl = avatarUrl;
        }

        public static DomainResult<GroupThread> Create(
            string name,
            string currencyCode,
            string? avatarUrl = null,
            DateTimeOffset? createdAt = null)
        {
            var nameResult = GroupThreadName.Create(name);
            if (nameResult.IsFailure)
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.GroupThread.NameValidationError(nameResult.Error!));
            }

            var currencyCodeResult = CurrencyCode.Create(currencyCode);
            if (currencyCodeResult.IsFailure)
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.Thread.CurrencyCodeValidationError(currencyCodeResult.Error!));
            }

            AvatarUrl? avatar = null;
            if (!string.IsNullOrWhiteSpace(avatarUrl))
            {
                var avatarUrlResult = AvatarUrl.Create(avatarUrl);
                if (avatarUrlResult.IsFailure)
                {
                    return DomainResult<GroupThread>.Failure(
                        DomainErrors.GroupThread.AvatarUrlValidationError(avatarUrlResult.Error!));
                }

                avatar = avatarUrlResult.Value;
            }

            return DomainResult<GroupThread>.Success(
                new GroupThread(
                    nameResult.Value!,
                    avatar,
                    currencyCodeResult.Value!,
                    createdAt ?? DateTimeOffset.UtcNow));
        }

        public DomainResult<GroupThread> AddMember(
            string displayName,
            int roleId,
            Guid? profileId = null,
            DateTimeOffset? joinedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            var createMemberResult = GroupThreadMember.Create(displayName, roleId, Id, profileId, joinedAt);
            if (createMemberResult.IsFailure)
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.GroupThread.CannotAddMember(createMemberResult.Error!));
            }

            if (profileId.HasValue && _members.Any(member => member.ProfileId == profileId))
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.GroupThread.IsAlreadyMember(profileId.Value, Id));
            }

            _members.Add(createMemberResult.Value!);
            Touch(joinedAt);

            return DomainResult<GroupThread>.Success(this);
        }

        public DomainResult<GroupThread> DeleteMember(Guid memberId, DateTimeOffset? removedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            var member = _members.FirstOrDefault(item => item.Id == memberId);
            if (member is null)
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.GroupThread.MemberNotFound(memberId));
            }

            var deleteMemberResult = member.Delete(removedAt);
            if (deleteMemberResult.IsFailure)
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.GroupThread.CannotDeleteMember(deleteMemberResult.Error!));
            }

            Touch(removedAt);

            return DomainResult<GroupThread>.Success(this);
        }

        public DomainResult<GroupThread> ChangeName(string name, DateTimeOffset? updatedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            var nameResult = GroupThreadName.Create(name);
            if (nameResult.IsFailure)
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.GroupThread.NameValidationError(nameResult.Error!));
            }

            Name = nameResult.Value!;
            Touch(updatedAt);

            return DomainResult<GroupThread>.Success(this);
        }

        public DomainResult<GroupThread> ChangeAvatarUrl(string? avatarUrl, DateTimeOffset? updatedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            if (string.IsNullOrWhiteSpace(avatarUrl))
            {
                AvatarUrl = null;
                Touch(updatedAt);
                return DomainResult<GroupThread>.Success(this);
            }

            var avatarUrlResult = AvatarUrl.Create(avatarUrl);
            if (avatarUrlResult.IsFailure)
            {
                return DomainResult<GroupThread>.Failure(
                    DomainErrors.GroupThread.AvatarUrlValidationError(avatarUrlResult.Error!));
            }

            AvatarUrl = avatarUrlResult.Value;
            Touch(updatedAt);

            return DomainResult<GroupThread>.Success(this);
        }
    }
}
