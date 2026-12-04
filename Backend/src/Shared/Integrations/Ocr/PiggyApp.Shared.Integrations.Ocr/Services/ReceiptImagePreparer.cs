using SkiaSharp;

namespace PiggyApp.Shared.Integrations.Ocr.Services
{
    internal static class ReceiptImagePreparer
    {
        // The SDK sends Base64 in JSON. Leave room for it within the Azure F0 4 MB limit.
        private const int MaxPhotoBytes = 2_950_000;
        private const int MaxDecodedPixels = 25_000_000;
        private const int MinImageEdge = 50;
        private const int JpegQuality = 85;

        internal static byte[]? Prepare(byte[] photo, CancellationToken ct)
        {
            if (photo.Length <= MaxPhotoBytes)
                return photo;

            using var stream = new SKMemoryStream(photo);
            using var codec = SKCodec.Create(stream);
            if (codec is null || codec.EncodedFormat is not (SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Png))
                return null;

            var sourceSize = codec.Info.Size;
            if ((long)sourceSize.Width * sourceSize.Height > MaxDecodedPixels
                || Math.Min(sourceSize.Width, sourceSize.Height) < MinImageEdge)
                return null;

            var sourceInfo = new SKImageInfo(sourceSize.Width, sourceSize.Height);
            using var bitmap = new SKBitmap();
            if (!bitmap.TryAllocPixels(sourceInfo)
                || codec.GetPixels(sourceInfo, bitmap.GetPixels()) != SKCodecResult.Success)
                return null;

            bitmap.SetImmutable();
            using var image = SKImage.FromBitmap(bitmap);
            var (width, height) = GetOrientedSize(codec.EncodedOrigin, sourceSize);
            var orientation = GetOrientationMatrix(codec.EncodedOrigin, sourceSize);
            var longestEdge = Math.Max(width, height);

            // Start at camera resolution when possible, then reduce both dimensions together.
            foreach (var maxEdge in (ReadOnlySpan<int>)[5000, 3000, 1600])
            {
                ct.ThrowIfCancellationRequested();
                var scale = Math.Min(1d, (double)maxEdge / longestEdge);
                var outputWidth = (int)Math.Round(width * scale);
                var outputHeight = (int)Math.Round(height * scale);
                if (Math.Min(outputWidth, outputHeight) < MinImageEdge)
                    return null;

                using var surface = SKSurface.Create(new SKImageInfo(outputWidth, outputHeight));
                if (surface is null)
                    return null;

                var canvas = surface.Canvas;
                canvas.Clear(SKColors.White);
                canvas.Scale((float)outputWidth / width, (float)outputHeight / height);
                canvas.Concat(orientation);
                canvas.DrawImage(image, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));

                using var snapshot = surface.Snapshot();
                using var jpeg = snapshot.Encode(SKEncodedImageFormat.Jpeg, JpegQuality);
                if (jpeg is { Size: <= MaxPhotoBytes })
                    return jpeg.ToArray();
            }

            return null;
        }

        private static (int Width, int Height) GetOrientedSize(SKEncodedOrigin origin, SKSizeI source) =>
            origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom
                ? (source.Height, source.Width)
                : (source.Width, source.Height);

        private static SKMatrix GetOrientationMatrix(SKEncodedOrigin origin, SKSizeI source) => origin switch
        {
            SKEncodedOrigin.TopRight => new(-1, 0, source.Width, 0, 1, 0, 0, 0, 1),
            SKEncodedOrigin.BottomRight => new(-1, 0, source.Width, 0, -1, source.Height, 0, 0, 1),
            SKEncodedOrigin.BottomLeft => new(1, 0, 0, 0, -1, source.Height, 0, 0, 1),
            SKEncodedOrigin.LeftTop => new(0, 1, 0, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightTop => new(0, -1, source.Height, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightBottom => new(0, -1, source.Height, -1, 0, source.Width, 0, 0, 1),
            SKEncodedOrigin.LeftBottom => new(0, 1, 0, -1, 0, source.Width, 0, 0, 1),
            _ => SKMatrix.Identity
        };
    }
}
