using Google.Api.Gax.Grpc;
using Google.Cloud.Vision.V1;
using Grpc.Core;
using PiggyApp.Shared.Integrations.Ocr.Services.Google;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class GoogleReceiptParserTests
{
    private const string ReceiptText = """
        SKLEP
        2026-11-08 12:34
        PARAGON FISKALNY
        Mleko 2 x 4,99 9,98 B
        SUMA PLN 9,98
        KARTA 9,98
        """;

    [Fact]
    public async Task ValidReceipt_UsesDocumentTextDetectionAndForwardsPhotoAndCancellation()
    {
        byte[] photo = [1, 2, 3, 4];
        using var cancellation = new CancellationTokenSource();
        var client = new StubClient();

        var result = await new GoogleReceiptParser(client).ParseReceiptAsync(photo, cancellation.Token);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal("PLN", result.Data!.CurrencyCode);
        Assert.Equal(new DateOnly(2026, 11, 8), result.Data.Date);
        var item = Assert.Single(result.Data.Items);
        Assert.Equal("Mleko", item.Name);
        Assert.Equal(9.98m, item.Total);
        Assert.Equal(2m, item.Quantity);
        Assert.Equal(4.99m, item.UnitPrice);
        var request = Assert.Single(client.Request!.Requests);
        Assert.Equal(photo, request.Image.Content.ToByteArray());
        Assert.Equal(Feature.Types.Type.DocumentTextDetection, Assert.Single(request.Features).Type);
        Assert.Equal("pl", Assert.Single(request.ImageContext.LanguageHints));
        Assert.Equal(cancellation.Token, client.Settings!.CancellationToken);
    }

    [Fact]
    public async Task SeparateOcrNameAndPriceBlocks_AreReconstructedBeforeReceiptParsing()
    {
        var client = new StubClient();
        client.Response.Responses[0].FullTextAnnotation = new TextAnnotation
        {
            // Vision's block reading order can place the entire price column after the name column.
            Text = "PARAGON FISKALNY\nChleb\nMleko\nSUMA PLN\n4,99A\n3,50B\n8,49",
            Pages =
            {
                new Page
                {
                    Width = 400,
                    Height = 150,
                    Blocks =
                    {
                        Block(Word("PARAGON", 10, 10), Word("FISKALNY", 90, 10),
                            Word("Chleb", 10, 40), Word("Mleko", 10, 70),
                            Word("SUMA", 10, 100), Word("PLN", 90, 100)),
                        Block(Word("4,99A", 260, 40), Word("3,50B", 260, 70), Word("8,49", 260, 100))
                    }
                }
            }
        };

        var result = await new GoogleReceiptParser(client).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal("PLN", result.Data!.CurrencyCode);
        Assert.Collection(result.Data.Items,
            item =>
            {
                Assert.Equal("Chleb", item.Name);
                Assert.Equal(4.99m, item.Total);
                Assert.Null(item.Quantity);
                Assert.Null(item.UnitPrice);
            },
            item =>
            {
                Assert.Equal("Mleko", item.Name);
                Assert.Equal(3.50m, item.Total);
                Assert.Null(item.Quantity);
                Assert.Null(item.UnitPrice);
            });

        static Block Block(params Word[] words) => new()
        {
            Paragraphs = { new Paragraph { Words = { words } } }
        };

        static Word Word(string text, int x, int y) => new()
        {
            Symbols = { text.Select(character => new Symbol { Text = character.ToString() }) },
            BoundingBox = new BoundingPoly
            {
                Vertices =
                {
                    new Vertex { X = x, Y = y },
                    new Vertex { X = x + 60, Y = y },
                    new Vertex { X = x + 60, Y = y + 15 },
                    new Vertex { X = x, Y = y + 15 }
                }
            }
        };
    }

    [Theory]
    [InlineData(null)]
    [InlineData(new byte[0])]
    public async Task EmptyPhoto_ReturnsBadRequestWithoutCallingGoogle(byte[]? photo)
    {
        var client = new StubClient();
        var result = await new GoogleReceiptParser(client).ParseReceiptAsync(photo!, CancellationToken.None);

        Assert.IsType<BadRequest>(result.Error);
        Assert.Null(client.Request);
    }

    [Fact]
    public async Task PreCancelledRequest_DoesNotCallGoogle()
    {
        var client = new StubClient();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new GoogleReceiptParser(client).ParseReceiptAsync([1], cancellation.Token));

        Assert.Null(client.Request);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CallerCancellationDuringRequest_Propagates(bool rpcError)
    {
        using var cancellation = new CancellationTokenSource();
        var client = new StubClient
        {
            BeforeResponse = cancellation.Cancel,
            Exception = rpcError ? new RpcException(new Status(StatusCode.Cancelled, "cancelled")) : null
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new GoogleReceiptParser(client).ParseReceiptAsync([1], cancellation.Token));
    }

    [Theory]
    [InlineData(StatusCode.InvalidArgument, 422)]
    [InlineData(StatusCode.PermissionDenied, 502)]
    [InlineData(StatusCode.Unauthenticated, 502)]
    [InlineData(StatusCode.ResourceExhausted, 502)]
    [InlineData(StatusCode.Unavailable, 502)]
    [InlineData(StatusCode.DeadlineExceeded, 502)]
    [InlineData(StatusCode.Cancelled, 502)]
    [InlineData(StatusCode.Internal, 502)]
    public async Task RpcFailure_ReturnsApplicationErrorWithoutProviderDetails(StatusCode code, int expectedStatus)
    {
        var client = new StubClient { Exception = new RpcException(new Status(code, "sensitive upstream detail")) };

        var result = await new GoogleReceiptParser(client).ParseReceiptAsync([1], CancellationToken.None);

        Assert.Equal(expectedStatus, result.Error!.Status);
        Assert.DoesNotContain("sensitive upstream detail", result.Error.Message);
    }

    [Theory]
    [InlineData(StatusCode.InvalidArgument, 422)]
    [InlineData(StatusCode.PermissionDenied, 502)]
    [InlineData(StatusCode.ResourceExhausted, 502)]
    [InlineData(StatusCode.DeadlineExceeded, 502)]
    public async Task PerImageError_IsHandledEvenWhenTextIsPresent(StatusCode code, int expectedStatus)
    {
        var client = new StubClient();
        client.Response.Responses[0].Error = new global::Google.Rpc.Status
        {
            Code = (int)code,
            Message = "sensitive upstream detail"
        };

        var result = await new GoogleReceiptParser(client).ParseReceiptAsync([1], CancellationToken.None);

        Assert.Equal(expectedStatus, result.Error!.Status);
        Assert.DoesNotContain("sensitive upstream detail", result.Error.Message);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TransportFailure_ReturnsBadGateway(bool timeout)
    {
        var client = new StubClient
        {
            Exception = timeout ? new TaskCanceledException() : new HttpRequestException()
        };

        var result = await new GoogleReceiptParser(client).ParseReceiptAsync([1], CancellationToken.None);

        Assert.IsType<BadGateway>(result.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task UnexpectedResponseCount_ReturnsBadGateway(int count)
    {
        var client = new StubClient { Response = new BatchAnnotateImagesResponse() };
        for (var i = 0; i < count; i++)
            client.Response.Responses.Add(new AnnotateImageResponse());

        var result = await new GoogleReceiptParser(client).ParseReceiptAsync([1], CancellationToken.None);

        Assert.IsType<BadGateway>(result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("SKLEP\nSUMA PLN 9,98")]
    public async Task NoRecognizableItems_ReturnsUnprocessableEntity(string? text)
    {
        var client = new StubClient();
        client.Response.Responses[0].FullTextAnnotation = text is null ? null : new TextAnnotation { Text = text };

        var result = await new GoogleReceiptParser(client).ParseReceiptAsync([1], CancellationToken.None);

        Assert.IsType<UnprocessableEntity>(result.Error);
    }

    [Fact]
    public async Task MultiplePages_ReturnsUnprocessableEntity()
    {
        var client = new StubClient();
        client.Response.Responses[0].FullTextAnnotation.Pages.Add(new Page());
        client.Response.Responses[0].FullTextAnnotation.Pages.Add(new Page());

        var result = await new GoogleReceiptParser(client).ParseReceiptAsync([1], CancellationToken.None);

        Assert.IsType<UnprocessableEntity>(result.Error);
    }

    private sealed class StubClient : ImageAnnotatorClient
    {
        public BatchAnnotateImagesResponse Response { get; set; } = new()
        {
            Responses = { new AnnotateImageResponse { FullTextAnnotation = new TextAnnotation { Text = ReceiptText } } }
        };

        public BatchAnnotateImagesRequest? Request { get; private set; }
        public CallSettings? Settings { get; private set; }
        public Exception? Exception { get; init; }
        public Action? BeforeResponse { get; init; }

        public override Task<BatchAnnotateImagesResponse> BatchAnnotateImagesAsync(
            BatchAnnotateImagesRequest request, CallSettings? callSettings = null)
        {
            Request = request;
            Settings = callSettings;
            BeforeResponse?.Invoke();
            return Exception is { } exception
                ? Task.FromException<BatchAnnotateImagesResponse>(exception)
                : Task.FromResult(Response);
        }
    }
}
