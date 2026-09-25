namespace PiggyApp.Expenses.Application.Expenses.Dtos.Responses
{
    public sealed record ExpensePreviewResponseDto(
        Guid Id,
        Guid ThreadId,
        string Name,
        string OriginalCurrencyCode,
        decimal FxRateOriginalToThread,
        decimal TotalOriginalCurrency,
        decimal TotalThreadCurrency,
        DateTimeOffset ExpenseDate,
        DateTimeOffset CreatedAt,
        DateTimeOffset UpdatedAt);
}