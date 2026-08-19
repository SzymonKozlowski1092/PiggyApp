using PiggyApp.Expenses.Domain.ValueObjects.ExpenseEvent;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class ExpenseEvent
    {
        public Guid Id { get; private set; }
        public Guid ThreadId { get; private set; }
        public Guid ExpenseId { get; private set; }
        public ExpenseEventCode Code { get; private set; } = default!;
        public ExpenseEventName Name { get; private set; } = default!;
        public ExpenseEventDescryption Description { get; private set; } = default!;
        public DateTimeOffset CreatedAt { get; private set; }

        public ExpenseEvent() { }

    }
}
