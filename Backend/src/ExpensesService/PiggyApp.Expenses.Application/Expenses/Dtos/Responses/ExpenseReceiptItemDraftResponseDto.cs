namespace PiggyApp.Expenses.Application.Expenses.Dtos.Responses
{
    public sealed record ExpenseReceiptItemDraftResponseDto(
        string Name,
        decimal? UnitCostOriginalCurrency,
        decimal? Quantity,
        decimal? TotalOriginalCurrency,
        int Position);
}
