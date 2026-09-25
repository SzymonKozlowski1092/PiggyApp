namespace PiggyApp.Expenses.Application.ExpensePayers.Dtos.Requests
{
    public sealed record UpdateExpensePayerRequestDto(
        Guid ThreadMemberId,
        decimal AmountPaidOriginalCurrency);
}
