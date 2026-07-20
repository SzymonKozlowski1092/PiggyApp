using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Errors;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public sealed class ContactThread : Thread
    {
        public ProfilePairKey? ProfilePairKey { get; private set; }

        private ContactThread() { }

        private ContactThread(
            CurrencyCode currencyCode,
            DateTimeOffset createdAt)
            : base(currencyCode, ThreadTypeConstants.ContactId, createdAt) { }

        public bool HasPlaceholderMember() => Members.Any(member => member.IsPlaceholder());

        private static DomainResult<ContactThread> Create(
            string creatorDisplayName,
            Guid creatorProfileId,
            string contactDisplayName,
            string currencyCode,
            DateTimeOffset? createdAt = null)
        {
            if (creatorProfileId == Guid.Empty)
            {
                return DomainResult<ContactThread>.Failure(
                    DomainErrors.ContactThread.CreatorProfileIdRequired());
            }

            var currencyCodeResult = CurrencyCode.Create(currencyCode);
            if (currencyCodeResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(
                    DomainErrors.Thread.CurrencyCodeValidationError(currencyCodeResult.Error!));
            }

            var creationTime = createdAt ?? DateTimeOffset.UtcNow;
            var contactThread = new ContactThread(currencyCodeResult.Value!, creationTime);

            var addCreatorResult = contactThread.AddMember(
                creatorDisplayName,
                ThreadMemberRoleConstants.OwnerId,
                creatorProfileId,
                creationTime);
            if (addCreatorResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(addCreatorResult.Error!);
            }

            return DomainResult<ContactThread>.Success(contactThread);
        }

        public static DomainResult<ContactThread> CreateWithPlaceholderMember(
            string creatorDisplayName,
            Guid creatorProfileId,
            string contactDisplayName,
            string currencyCode,
            DateTimeOffset? createdAt = null)
        {
            var creationTime = createdAt ?? DateTimeOffset.UtcNow;

            var contactThreadResult = Create(
                creatorDisplayName,
                creatorProfileId,
                contactDisplayName,
                currencyCode,
                creationTime);
            if (contactThreadResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(contactThreadResult.Error!);
            }

            var addPlaceholderResult = contactThreadResult.Value!.AddMember(
                contactDisplayName,
                ThreadMemberRoleConstants.OwnerId,
                joinedAt: creationTime);
            if (addPlaceholderResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(addPlaceholderResult.Error!);
            }

            return DomainResult<ContactThread>.Success(contactThreadResult.Value!);
        }

        public static DomainResult<ContactThread> CreateWithUserMember(
            string creatorDisplayName,
            Guid creatorProfileId,
            string contactDisplayName,
            Guid contactProfileId,
            string currencyCode,
            DateTimeOffset? createdAt = null)
        {
            var creationTime = createdAt ?? DateTimeOffset.UtcNow;

            var contactThreadResult = Create(
                creatorDisplayName,
                creatorProfileId,
                contactDisplayName,
                currencyCode,
                creationTime);
            if (contactThreadResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(contactThreadResult.Error!);
            }

            var addUserResult = contactThreadResult.Value!.AddMember(
                contactDisplayName,
                ThreadMemberRoleConstants.OwnerId,
                contactProfileId,
                joinedAt: creationTime);
            if (addUserResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(addUserResult.Error!);
            }

            var profilePairKeyResult = ProfilePairKey.Create(
                creatorProfileId,
                contactProfileId);
            if (profilePairKeyResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(profilePairKeyResult.Error!);
            }

            contactThreadResult.Value.ProfilePairKey = profilePairKeyResult.Value!;

            return DomainResult<ContactThread>.Success(contactThreadResult.Value!);
        }

        public DomainResult<ContactThread> ClaimPlaceholderMember(
            Guid profileId,
            DateTimeOffset? joinedAt = null)
        {
            var placeholderMember = Members.SingleOrDefault(member => member.IsPlaceholder());
            if (placeholderMember is null)
            {
                return DomainResult<ContactThread>.Failure(
                    DomainErrors.ContactThread.PlaceholderMemberNotFound());
            }

            var assignProfileResult = AssignProfileToMember(placeholderMember, profileId, joinedAt);
            if (assignProfileResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(assignProfileResult.Error!);
            }

            var profileIds = Members
                .Where(member => member.ProfileId.HasValue && member.DeletedAt == null)
                .Select(member => member.ProfileId!.Value)
                .ToArray();

            if (profileIds.Length != 2)
            {
                return DomainResult<ContactThread>.Failure(
                    DomainErrors.ContactThread.RequiresTwoProfileMembers());
            }

            var profilePairKeyResult =
                ProfilePairKey.Create(
                profileIds[0],
                profileIds[1]);
            if (profilePairKeyResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(profilePairKeyResult.Error!);
            }

            ProfilePairKey = profilePairKeyResult.Value!;

            return DomainResult<ContactThread>.Success(this);
        }

        public DomainResult<ThreadMember> GetMember(Guid profileId)
        {
            var member = Members.SingleOrDefault(item =>
                item.ProfileId == profileId &&
                item.LeftAt is null &&
                item.DeletedAt is null);

            return member is null
                ? DomainResult<ThreadMember>.Failure(DomainErrors.ContactThread.ProfileIsNotMember(profileId))
                : DomainResult<ThreadMember>.Success(member);
        }

        public DomainResult<ThreadMember> GetOtherMember(Guid profileId)
        {
            var currentMemberResult = GetMember(profileId);
            if (currentMemberResult.IsFailure)
            {
                return DomainResult<ThreadMember>.Failure(currentMemberResult.Error!);
            }

            var otherMember = Members.SingleOrDefault(item =>
                item.Id != currentMemberResult.Value!.Id &&
                item.LeftAt is null &&
                item.DeletedAt is null);

            return otherMember is null
                ? DomainResult<ThreadMember>.Failure(DomainErrors.ContactThread.OtherMemberNotFound())
                : DomainResult<ThreadMember>.Success(otherMember);
        }

        public DomainResult<ContactThread> ChangeContactNameFor(
            Guid profileId,
            string displayName,
            DateTimeOffset? updatedAt = null)
        {
            var otherMemberResult = GetOtherMember(profileId);
            if (otherMemberResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(otherMemberResult.Error!);
            }

            var changeNameResult = otherMemberResult.Value!.ChangeDisplayName(displayName);
            if (changeNameResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(changeNameResult.Error!);
            }

            Touch(updatedAt);

            return DomainResult<ContactThread>.Success(this);
        }

        protected override DomainResult ValidateAddingMember(int roleId, Guid? profileId)
        {
            if (Members.Count >= 2)
            {
                return DomainResult.Failure(
                    DomainErrors.ContactThread.MemberLimitReached());
            }

            if (roleId != ThreadMemberRoleConstants.OwnerId)
            {
                return DomainResult.Failure(
                    DomainErrors.ContactThread.InvalidMemberRole());
            }

            return DomainResult.Success();
        }

        protected override DomainResult ValidateDeletingMember(ThreadMember member) =>
            DomainResult.Failure(DomainErrors.ContactThread.MemberCannotBeDeleted());
    }
}
