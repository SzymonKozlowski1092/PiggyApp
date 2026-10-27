namespace PiggyApp.Frontend.Presentation.Abstractions.Media;

public interface IReceiptPhotoPicker
{
    Task<ReceiptPhoto?> PickAsync(CancellationToken ct = default);
}

public sealed record ReceiptPhoto(byte[] Content, string ContentType)
{
    public const int MaxBytes = Application.Expenses.Commands.ParseExpenseReceiptCommand.MaxReceiptPhotoBytes;
}
