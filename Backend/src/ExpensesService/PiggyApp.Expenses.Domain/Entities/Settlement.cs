using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Services.Settlement;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class Settlement
    {
        public Guid Id { get; private set; }
        public Guid ThreadId { get; private set; }
        public CurrencyCode ThreadCurrencyCode { get; private set; } = null!;

        public Guid FromThreadMemberId { get; private set; }
        public Guid ToThreadMemberId { get; private set; }
        public Guid RecordedByThreadMemberId { get; private set; }
        public Amount AmountThreadCurrency { get; private set; } = null!;

        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        private Settlement() { }

        private Settlement(
            Guid threadId,
            CurrencyCode threadCurrencyCode,
            Guid fromThreadMemberId,
            Guid toThreadMemberId,
            Guid recorderByThreadMemberId,
            Amount amountThreadCurrency,
            DateTimeOffset? createdAt = null)
        {
            Id = Guid.NewGuid();
            ThreadId = threadId;
            ThreadCurrencyCode = threadCurrencyCode;

            FromThreadMemberId = fromThreadMemberId;
            ToThreadMemberId = toThreadMemberId;
            RecordedByThreadMemberId = recorderByThreadMemberId;
            AmountThreadCurrency = amountThreadCurrency;

            CreatedAt = createdAt ?? DateTimeOffset.UtcNow;
        }

        public static DomainResult<Settlement> Create(
            Guid threadId,
            string threadCurrencyCode,
            Guid fromThreadMemberId,
            Guid toThreadMemberId,
            Guid recorderByThreadMemberId,
            decimal amountThreadCurrency,
            DateTimeOffset? createdAt = null)
        {
            var now = createdAt ?? DateTimeOffset.UtcNow;

            if (recorderByThreadMemberId != fromThreadMemberId &&
                recorderByThreadMemberId != toThreadMemberId)
                return DomainResult<Settlement>.Failure(
                    DomainErrors.Settlement.CanBeModifiedOnlyBySenderOrReceiver());

            var createResult = SettlementValidator.Validate(
                threadCurrencyCode, out var validCurrencyCode,
                amountThreadCurrency, out var validAmount,
                threadId, fromThreadMemberId, toThreadMemberId, recorderByThreadMemberId);
            if (createResult.IsFailure)
                return DomainResult<Settlement>.Failure(createResult.Error!);

            return DomainResult<Settlement>.Success(
                new Settlement(
                    threadId,
                    validCurrencyCode!,
                    fromThreadMemberId,
                    toThreadMemberId,
                    recorderByThreadMemberId,
                    validAmount!,
                    createdAt));
        }
    }
}
