namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class ExpensePayers
    {
        public Guid ExpenseId { get; private set; }
        public Guid ThreadMemberId { get; private set; }
    }
}
