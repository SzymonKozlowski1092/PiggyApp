namespace PiggyApp.Expenses.Application.ExpensePayers.Dtos.Responses
{
    public sealed record ExpensePayerResponseDto(
        Guid ExpenseId,
        Guid ThreadMemberId,
        decimal AmountPaidOriginalCurrency,
        decimal AmountPaidThreadCurrency);
}
