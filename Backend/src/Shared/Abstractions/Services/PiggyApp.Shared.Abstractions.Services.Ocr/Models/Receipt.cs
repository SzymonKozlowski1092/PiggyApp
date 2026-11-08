namespace PiggyApp.Shared.Abstractions.Services.Ocr.Models
{
    public sealed record Receipt(
        List<ReceiptItem> Items,
        string? CurrencyCode,
        DateOnly? Date,
        bool RequiresReview = false
    );
}
