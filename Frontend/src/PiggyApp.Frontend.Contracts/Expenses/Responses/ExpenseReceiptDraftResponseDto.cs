namespace PiggyApp.Frontend.Contracts.Expenses.Responses;

public sealed record ExpenseReceiptDraftResponseDto(
    Guid ThreadId,
    string? Name,
    string? OriginalCurrencyCode,
    DateOnly? ExpenseDate,
    List<ExpenseReceiptItemDraftResponseDto> Items,
    bool RequiresReview = false);

public sealed record ExpenseReceiptItemDraftResponseDto(
    string Name,
    decimal? UnitCostOriginalCurrency,
    decimal? Quantity,
    decimal? TotalOriginalCurrency,
    int Position);
