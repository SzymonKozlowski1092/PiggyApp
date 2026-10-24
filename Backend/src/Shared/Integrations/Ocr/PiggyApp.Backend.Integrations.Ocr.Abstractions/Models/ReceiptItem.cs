namespace PiggyApp.Backend.Integrations.Ocr.Abstractions.Models
{
    public sealed record ReceiptItem(
        string Name,
        decimal Total,
        int? Quantity,
        decimal? UnitPrice
    );
}
