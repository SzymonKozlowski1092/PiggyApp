using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class Settlement
    {
        public Guid Id { get; private set; }
        public Guid ThreadId { get; private set; }
        public CurrencyCode ThreadCurrencyCode { get; private set; } = default!;

        public Guid FromThreadMemberId { get; private set; }
        public Guid ToThreadMemberId { get; private set; }
        public Guid RecordedByThreadMemberId { get; private set; }
        public Amount AmountThreadCurrency { get; private set; } = default!;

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
            if(threadId == default)
                return DomainResult<Settlement>.Failure(DomainErrors.Settlement.ThreadIdRequired());

            var createThreadCurrencyCodeResult = CurrencyCode.Create(threadCurrencyCode);
            if (createThreadCurrencyCodeResult.IsFailure)
                return DomainResult<Settlement>.Failure(createThreadCurrencyCodeResult.Error!);

            if(fromThreadMemberId == default)
                return DomainResult<Settlement>.Failure(DomainErrors.Settlement.FromThreadMemberIdRequired());

            if(toThreadMemberId == default)
                return DomainResult<Settlement>.Failure(DomainErrors.Settlement.ToThreadMemberIdRequired());

            if(recorderByThreadMemberId == default)
                return DomainResult<Settlement>.Failure(DomainErrors.Settlement.RecordedByThreadMemberIdRequired());

            if(amountThreadCurrency <= 0)
                return DomainResult<Settlement>.Failure(DomainErrors.Settlement.AmountMustBeGreaterThanZero());

            var amountResult = Amount.Create(amountThreadCurrency);
            if (amountResult.IsFailure)
                return DomainResult<Settlement>.Failure(amountResult.Error!);

            return DomainResult<Settlement>.Success(
                new Settlement(
                    threadId,
                    createThreadCurrencyCodeResult.Value!,
                    fromThreadMemberId,
                    toThreadMemberId,
                    recorderByThreadMemberId,
                    amountResult.Value!,
                    createdAt));
        }
    }
}
