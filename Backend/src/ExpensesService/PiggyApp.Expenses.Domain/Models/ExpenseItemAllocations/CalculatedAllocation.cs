namespace PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations
{
    internal sealed record CalculatedAllocation(
        Guid ThreadMemberId,
        decimal SplitWeight,
        decimal AmountOwedOriginalCurrency,
        decimal AmountOwedThreadCurrency);
}
