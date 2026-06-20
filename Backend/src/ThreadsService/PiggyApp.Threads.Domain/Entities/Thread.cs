using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Domain.Entities
{
    public abstract class Thread
    {
        public Guid Id { get; private set; }

        public CurrencyCode CurrencyCode { get; private set; } = null!;

        public int ThreadTypeId { get; private set; }
        public ThreadType ThreadType { get; private set; } = null!;

        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        protected Thread() { }

        protected Thread(
            CurrencyCode currencyCode,
            int threadTypeId,
            DateTimeOffset createdAt)
        {
            Id = Guid.NewGuid();
            CurrencyCode = currencyCode;
            ThreadTypeId = threadTypeId;
            CreatedAt = createdAt;
            UpdatedAt = createdAt;
        }

        public DomainResult<Thread> ChangeCurrencyCode(string currencyCode, DateTimeOffset? updatedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.DeletedThreadCannotBeModified());
            }

            var currencyCodeResult = CurrencyCode.Create(currencyCode);
            if (currencyCodeResult.IsFailure)
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.CurrencyCodeValidationError(currencyCodeResult.Error!));
            }

            CurrencyCode = currencyCodeResult.Value!;
            Touch(updatedAt);

            return DomainResult<Thread>.Success(this);
        }

        public DomainResult<Thread> Delete(DateTimeOffset? deletedAt = null)
        {
            if (IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.AlreadyDeleted());
            }

            var now = deletedAt ?? DateTimeOffset.UtcNow;

            DeletedAt = now;
            UpdatedAt = now;

            return DomainResult<Thread>.Success(this);
        }

        public bool IsDeleted() => DeletedAt.HasValue;

        public DomainResult<Thread> Restore(DateTimeOffset? restoredAt = null)
        {
            if (!IsDeleted())
            {
                return DomainResult<Thread>.Failure(
                    DomainErrors.Thread.NotDeleted());
            }

            DeletedAt = null;
            Touch(restoredAt);

            return DomainResult<Thread>.Success(this);
        }

        protected void Touch(DateTimeOffset? updatedAt = null)
        {
            UpdatedAt = updatedAt ?? DateTimeOffset.UtcNow;
        }
    }
}
