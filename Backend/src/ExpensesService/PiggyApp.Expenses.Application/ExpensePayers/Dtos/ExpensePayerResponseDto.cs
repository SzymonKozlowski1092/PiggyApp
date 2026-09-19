namespace PiggyApp.Expenses.Application.ExpensePayers.Dtos
{
    public sealed record ExpensePayerResponseDto(
        Guid ExpenseId,
        Guid ThreadMemberId,
        decimal AmountPaidOriginalCurrency,
        decimal AmountPaidThreadCurrency);
}
