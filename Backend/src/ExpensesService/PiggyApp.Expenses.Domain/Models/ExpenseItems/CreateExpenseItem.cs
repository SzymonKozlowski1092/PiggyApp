using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;

namespace PiggyApp.Expenses.Domain.Models.ExpenseItems
{
    public sealed record CreateExpenseItem(
        string Name,
        decimal UnitCostOriginalCurrency,
        decimal Quantity,
        SplitDefinition Split,
        int Position = 0);
}
