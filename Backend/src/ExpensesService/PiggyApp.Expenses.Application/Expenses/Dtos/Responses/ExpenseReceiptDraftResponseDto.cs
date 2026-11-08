namespace PiggyApp.Expenses.Application.Expenses.Dtos.Responses
{
    public sealed record ExpenseReceiptDraftResponseDto(
        Guid ThreadId,
        string? Name,
        string? OriginalCurrencyCode,
        DateOnly? ExpenseDate,
        List<ExpenseReceiptItemDraftResponseDto> Items,
        bool RequiresReview = false);
}
