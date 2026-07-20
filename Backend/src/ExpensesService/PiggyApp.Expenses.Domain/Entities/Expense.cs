using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Backend.Shared.Domain.ValueObjects;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class Expense
    {
        public Guid Id { get; private set; }
        public ExpenseName Name { get; private set; } = default!;

        public CurrencyCode OriginalCurrencyCode { get; private set; } = default!;
        public CurrencyCode ThreadCurrencyCode { get; private set; } = default!;

        public decimal FxRateOriginalToThread { get; private set; }
        public decimal TotalOriginalCurrency { get; private set; }
        public decimal TotalThreadCurrency { get; private set; }

        public DateTimeOffset ExpenseDate { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        public Guid CreatedByThreadMemberId { get; private set; }
        public Guid ThreadId { get; private set; }
    }
}
