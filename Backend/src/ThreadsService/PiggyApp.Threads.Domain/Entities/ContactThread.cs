using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Errors;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public sealed class ContactThread : Thread
    {
        public Guid UserHigherId { get; private set; }
        public Guid UserLowerId { get; private set; }
        public ContactName? CustomNameForHigherUser { get; private set; }
        public ContactName? CustomNameForLowerUser { get; private set; }

        private ContactThread() { }

        private ContactThread(
            Guid userHigherId,
            Guid userLowerId,
            CurrencyCode currencyCode,
            DateTimeOffset createdAt)
            : base(currencyCode, ThreadTypeConstants.ContactId, createdAt)
        {
            UserHigherId = userHigherId;
            UserLowerId = userLowerId;
        }

        public static DomainResult<ContactThread> Create(
            Guid firstUserId,
            Guid secondUserId,
            string currencyCode,
            DateTimeOffset? createdAt = null)
        {
            if (firstUserId == Guid.Empty || secondUserId == Guid.Empty)
            {
                return DomainResult<ContactThread>.Failure(
                    DomainErrors.ContactThread.UserIdRequired());
            }

            if (firstUserId == secondUserId)
            {
                return DomainResult<ContactThread>.Failure(
                    DomainErrors.ContactThread.UsersMustBeDifferent());
            }

            var currencyCodeResult = CurrencyCode.Create(currencyCode);
            if (currencyCodeResult.IsFailure)
            {
                return DomainResult<ContactThread>.Failure(
                    DomainErrors.Thread.CurrencyCodeValidationError(currencyCodeResult.Error!));
            }

            var (higherId, lowerId) = OrderUserIds(firstUserId, secondUserId);

            return DomainResult<ContactThread>.Success(
                new ContactThread(
                    higherId,
                    lowerId,
                    currencyCodeResult.Value!,
                    createdAt ?? DateTimeOffset.UtcNow));
        }

        public static (Guid HigherId, Guid LowerId) OrderUserIds(Guid firstUserId, Guid secondUserId) =>
            firstUserId.CompareTo(secondUserId) > 0
                ? (firstUserId, secondUserId)
                : (secondUserId, firstUserId);

        public bool ContainsUser(Guid userId) =>
            UserHigherId == userId || UserLowerId == userId;

        public DomainResult<Guid> GetOtherUserId(Guid userId)
        {
            if (userId == UserHigherId)
            {
                return DomainResult<Guid>.Success(UserLowerId);
            }

            if (userId == UserLowerId)
            {
                return DomainResult<Guid>.Success(UserHigherId);
            }

            return DomainResult<Guid>.Failure(
                DomainErrors.ContactThread.UserIsNotParticipant(userId));
        }

        public DomainResult<ContactName?> GetCustomNameFor(Guid userId)
        {
            if (userId == UserHigherId)
            {
                return DomainResult<ContactName?>.Success(CustomNameForHigherUser);
            }

            if (userId == UserLowerId)
            {
                return DomainResult<ContactName?>.Success(CustomNameForLowerUser);
            }

            return DomainResult<ContactName?>.Failure(
                DomainErrors.ContactThread.UserIsNotParticipant(userId));
        }

        public DomainResult<ContactThread> ChangeCustomName(
            Guid userId,
            string? customName,
            DateTimeOffset? updatedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<ContactThread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            if (!ContainsUser(userId))
            {
                return DomainResult<ContactThread>.Failure(
                    DomainErrors.ContactThread.UserIsNotParticipant(userId));
            }

            ContactName? name = null;
            if (customName is not null)
            {
                var nameResult = ContactName.Create(customName);
                if (nameResult.IsFailure)
                {
                    return DomainResult<ContactThread>.Failure(
                        DomainErrors.ContactThread.NameValidationError(nameResult.Error!));
                }

                name = nameResult.Value;
            }

            if (userId == UserHigherId)
            {
                CustomNameForHigherUser = name;
            }
            else
            {
                CustomNameForLowerUser = name;
            }

            Touch(updatedAt);

            return DomainResult<ContactThread>.Success(this);
        }
    }
}
