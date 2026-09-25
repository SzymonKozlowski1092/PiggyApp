namespace PiggyApp.Expenses.Api.Models.Expenses
{
    public sealed record CreateExpenseRequestDto(
        string Name,
        string OriginalCurrencyCode,
        DateTimeOffset ExpenseDate,
        Guid CreatedByThreadMemberId);
}
