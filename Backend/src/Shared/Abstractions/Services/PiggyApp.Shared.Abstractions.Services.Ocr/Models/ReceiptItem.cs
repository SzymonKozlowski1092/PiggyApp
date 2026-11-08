namespace PiggyApp.Shared.Abstractions.Services.Ocr.Models
{
    public sealed record ReceiptItem(
        string Name,
        decimal? Total,
        decimal? Quantity,
        decimal? UnitPrice
    );
}
