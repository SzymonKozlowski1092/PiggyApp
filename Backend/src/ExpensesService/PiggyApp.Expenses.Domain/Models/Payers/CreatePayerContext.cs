namespace PiggyApp.Expenses.Domain.Models.Payers
{
    internal sealed record CreatePayerContext(
        Guid ExpenseId,
        decimal TotalOriginalCurrency,
        decimal TotalThreadCurrency,
        int ThreadCurrencyPrecision);
}
