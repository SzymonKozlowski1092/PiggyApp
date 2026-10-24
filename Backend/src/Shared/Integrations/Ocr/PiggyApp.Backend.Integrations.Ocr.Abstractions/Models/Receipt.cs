namespace PiggyApp.Backend.Integrations.Ocr.Abstractions.Models
{
    public sealed record Receipt(
        List<ReceiptItem> Items,
        string? CurrencyCode,
        DateOnly? Date
    );
}
