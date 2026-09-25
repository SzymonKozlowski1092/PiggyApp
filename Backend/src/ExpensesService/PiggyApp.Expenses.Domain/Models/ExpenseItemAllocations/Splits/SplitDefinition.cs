namespace PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits
{
    public abstract record SplitDefinition
    {
        public abstract int SplitMethodId { get; }

        public abstract IEnumerable<Guid> GetThreadMemberIds();
    }
}
