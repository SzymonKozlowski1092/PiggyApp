using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Domain.Models.ExpenseItems
{
    internal sealed record CreateExpenseItemContext(
        Guid ExpenseId,
        FxRate FxRateOriginalToThread,
        int OriginalCurrencyPrecision, 
        int ThreadCurrencyPrecision);
}
