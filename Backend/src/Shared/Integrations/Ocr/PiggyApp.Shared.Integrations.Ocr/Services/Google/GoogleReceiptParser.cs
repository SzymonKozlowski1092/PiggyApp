using Google.Cloud.Vision.V1;
using Grpc.Core;
using PiggyApp.Shared.Abstractions.Services.Ocr.Models;
using PiggyApp.Shared.Abstractions.Services.Ocr.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;

namespace PiggyApp.Shared.Integrations.Ocr.Services.Google;

public sealed class GoogleReceiptParser(ImageAnnotatorClient client) : IReceiptParser
{
    public async Task<ApplicationResult<Receipt>> ParseReceiptAsync(byte[] receiptPhoto, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (receiptPhoto is null || receiptPhoto.Length == 0)
            return ApplicationResult<Receipt>.Failure(new BadRequest("Receipt photo is required."));

        var request = new BatchAnnotateImagesRequest
        {
            Requests =
            {
                new AnnotateImageRequest
                {
                    Image = Image.FromBytes(receiptPhoto),
                    Features = { new Feature { Type = Feature.Types.Type.DocumentTextDetection } },
                    ImageContext = new ImageContext { LanguageHints = { "pl" } }
                }
            }
        };

        try
        {
            var response = await client.BatchAnnotateImagesAsync(request, ct).ConfigureAwait(false);
            ct.ThrowIfCancellationRequested();

            if (response is null || response.Responses.Count != 1)
                return Unavailable("Google Cloud Vision returned an invalid response.");

            var image = response.Responses[0];
            // Batch RPCs can succeed while the individual image has an error.
            if (image.Error is { Code: not 0 } error)
                return MapError((StatusCode)error.Code);

            var annotation = image.FullTextAnnotation;
            if (annotation is null)
                return Unreadable("No receipt text could be recognized.");

            if (annotation.Pages.Count > 1)
                return Unreadable("The image must contain exactly one recognizable receipt.");

            return PolishReceiptTextParser.Parse(GoogleDocumentTextReader.Read(annotation));
        }
        catch (RpcException ex)
        {
            ct.ThrowIfCancellationRequested();
            return MapError(ex.StatusCode);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return Unavailable("Google Cloud Vision receipt analysis timed out.");
        }
        catch (HttpRequestException)
        {
            ct.ThrowIfCancellationRequested();
            return Unavailable("Google Cloud Vision is unavailable.");
        }
    }

    private static ApplicationResult<Receipt> MapError(StatusCode code) => code switch
    {
        StatusCode.InvalidArgument => Unreadable("Google Cloud Vision could not process the receipt image."),
        StatusCode.DeadlineExceeded => Unavailable("Google Cloud Vision receipt analysis timed out."),
        _ => Unavailable("Google Cloud Vision could not complete the receipt analysis.")
    };

    private static ApplicationResult<Receipt> Unreadable(string message) =>
        ApplicationResult<Receipt>.Failure(new UnprocessableEntity(message));

    private static ApplicationResult<Receipt> Unavailable(string message) =>
        ApplicationResult<Receipt>.Failure(new BadGateway(message));
}
