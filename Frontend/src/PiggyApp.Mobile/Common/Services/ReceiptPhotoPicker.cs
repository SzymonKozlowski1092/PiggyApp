using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;
using PiggyApp.Frontend.Presentation.Abstractions.Media;

namespace PiggyApp.Mobile.Common.Services;

internal sealed class ReceiptPhotoPicker : IReceiptPhotoPicker
{
    private static readonly FilePickerFileType ReceiptFileTypes = new(
        new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            [DevicePlatform.Android] = ["image/jpeg", "image/png"],
            [DevicePlatform.iOS] = ["public.jpeg", "public.png"],
            [DevicePlatform.MacCatalyst] = ["public.jpeg", "public.png"],
            [DevicePlatform.WinUI] = [".jpg", ".jpeg", ".png"]
        });

    public async Task<ReceiptPhoto?> PickAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var file = await MainThread.InvokeOnMainThreadAsync(() =>
        {
            ct.ThrowIfCancellationRequested();
            return FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Wybierz zdjęcie paragonu",
                FileTypes = ReceiptFileTypes
            });
        });
        ct.ThrowIfCancellationRequested();
        if (file is null) return null;

        await using var stream = await file.OpenReadAsync();
        using var content = new MemoryStream();
        var buffer = new byte[81920];
        // One extra byte lets the form report an oversized file without loading it in full.
        var remaining = ReceiptPhoto.MaxBytes + 1;
        while (remaining > 0)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(0, Math.Min(buffer.Length, remaining)), ct);
            if (read == 0) break;
            content.Write(buffer, 0, read);
            remaining -= read;
        }

        ct.ThrowIfCancellationRequested();
        var bytes = content.ToArray();
        return new ReceiptPhoto(bytes, GetContentType(bytes));
    }

    private static string GetContentType(ReadOnlySpan<byte> content)
    {
        ReadOnlySpan<byte> jpegSignature = [0xFF, 0xD8, 0xFF];
        ReadOnlySpan<byte> pngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        if (content.StartsWith(jpegSignature)) return "image/jpeg";
        if (content.StartsWith(pngSignature)) return "image/png";
        return "application/octet-stream";
    }
}
