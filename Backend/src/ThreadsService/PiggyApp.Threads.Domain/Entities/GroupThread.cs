using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Errors;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public sealed class GroupThread : Thread
    {
        public GroupThreadName Name { get; private set; } = null!;
        public AvatarUrl? AvatarUrl { get; private set; }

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
            Guid creatorProfileId,
            string creatorDisplayName,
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

            var now = createdAt ?? DateTimeOffset.UtcNow;

            var groupThread = new GroupThread(
                nameResult.Value!,
                avatar,
                currencyCodeResult.Value!,
                now);

            groupThread.AddMember(
                creatorDisplayName, 
                ThreadMemberRoleConstants.OwnerId,
                creatorProfileId,
                now);

            return DomainResult<GroupThread>.Success(groupThread);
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

        protected override DomainResult ValidateAddingMember(int roleId, Guid? profileId) => DomainResult.Success();
        protected override DomainResult ValidateDeletingMember(ThreadMember member) => DomainResult.Success();
    }
}
