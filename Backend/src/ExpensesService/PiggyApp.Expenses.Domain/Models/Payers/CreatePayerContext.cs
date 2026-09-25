using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Domain.Models.Payers
{
    internal sealed record CreatePayerContext(
        Guid ExpenseId,
        Amount TotalOriginalCurrency,
        Amount TotalThreadCurrency,
        int OriginalCurrencyPrecision,
        int ThreadCurrencyPrecision);
}
