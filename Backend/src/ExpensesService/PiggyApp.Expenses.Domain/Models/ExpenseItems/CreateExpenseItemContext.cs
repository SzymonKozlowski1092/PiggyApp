namespace PiggyApp.Expenses.Domain.Models.ExpenseItems
{
    internal sealed record CreateExpenseItemContext(
        Guid ExpenseId,
        decimal FxRateOriginalToThread,
        int OriginalCurrencyPrecision, 
        int ThreadCurrencyPrecision);
}
