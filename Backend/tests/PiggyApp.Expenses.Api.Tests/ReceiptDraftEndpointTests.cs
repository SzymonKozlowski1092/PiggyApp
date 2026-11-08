using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Shared.Utils.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Api.Controllers;
using PiggyApp.Expenses.Application.Expenses.Commands.ParseExpenseReceipt;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class ReceiptDraftEndpointTests
{
    [Theory]
    [InlineData("image/jpeg", "jpeg")]
    [InlineData("image/png", "png")]
    public async Task Post_WhenAuthenticated_ReturnsDraftWithoutCreatingExpense(string contentType, string imageKind)
    {
        var threadId = Guid.NewGuid();
        var expected = new ExpenseReceiptDraftResponseDto(threadId, "Groceries", "PLN", new DateOnly(2026, 10, 24),
        [
            new("Apples", 7.99m, 0.375m, 3.00m, 0),
            new("Bread", null, null, 4.50m, 1),
            new("Name only", null, null, null, 2)
        ], RequiresReview: true);
        var handler = new StubHandler(ApplicationResult<ExpenseReceiptDraftResponseDto>.Success(expected));
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: true);
        var bytes = ImageBytes(imageKind);
        using var form = PhotoForm(bytes, contentType);

        using var response = await client.PostAsync(Path(threadId), form);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Null(response.Headers.Location);
        var actual = await response.Content.ReadFromJsonAsync<ExpenseReceiptDraftResponseDto>();
        Assert.NotNull(actual);
        Assert.Equal(expected.ThreadId, actual.ThreadId);
        Assert.Equal(expected.Name, actual.Name);
        Assert.Equal(expected.OriginalCurrencyCode, actual.OriginalCurrencyCode);
        Assert.Equal(expected.ExpenseDate, actual.ExpenseDate);
        Assert.Equal(expected.Items, actual.Items);
        Assert.True(actual.RequiresReview);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("2026-10-24", json.RootElement.GetProperty("expenseDate").GetString());
        Assert.Equal(0.375m, json.RootElement.GetProperty("items")[0].GetProperty("quantity").GetDecimal());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("items")[1].GetProperty("quantity").ValueKind);
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("items")[2].GetProperty("totalOriginalCurrency").ValueKind);
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("items")[2].GetProperty("unitCostOriginalCurrency").ValueKind);
        Assert.True(json.RootElement.GetProperty("requiresReview").GetBoolean());
        Assert.NotNull(handler.Request);
        Assert.Equal(threadId, handler.Request.ThreadId);
        Assert.Equal(bytes, handler.Request.ReceiptPhoto);
        Assert.Equal(1, handler.Calls);
        Assert.True(handler.CancellationToken.CanBeCanceled);
    }

    [Fact]
    public async Task Post_WithoutAuthentication_ReturnsUnauthorizedWithoutDispatchingCommand()
    {
        var handler = SuccessfulHandler();
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: false);
        using var form = PhotoForm(ImageBytes("jpeg"), "image/jpeg");

        using var response = await client.PostAsync(Path(Guid.NewGuid()), form);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Post_WithMissingOrEmptyPhoto_ReturnsBadRequest(bool includeEmptyFile)
    {
        var handler = SuccessfulHandler();
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: true);
        using var form = includeEmptyFile ? PhotoForm([], "image/jpeg") : new MultipartFormDataContent();
        if (!includeEmptyFile)
            form.Add(new StringContent("Receipt upload without a file"), "description");
        var path = Path(Guid.NewGuid());

        using var response = await client.PostAsync(path, form);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, path);
        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [InlineData("receiptPhoto")]
    [InlineData("anotherPhoto")]
    public async Task Post_WithMultipleFiles_ReturnsBadRequest(string extraFieldName)
    {
        var handler = SuccessfulHandler();
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: true);
        using var form = PhotoForm(ImageBytes("jpeg"), "image/jpeg");
        AddPhoto(form, ImageBytes("png"), "image/png", extraFieldName);
        var path = Path(Guid.NewGuid());

        using var response = await client.PostAsync(path, form);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, path);
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public async Task Post_WithPhotoLargerThanTenMiB_ReturnsPayloadTooLarge()
    {
        var handler = SuccessfulHandler();
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: true);
        var bytes = new byte[ParseExpenseReceiptCommand.MaxReceiptPhotoBytes + 1];
        ImageBytes("jpeg").CopyTo(bytes, 0);
        using var form = PhotoForm(bytes, "image/jpeg");
        var path = Path(Guid.NewGuid());

        using var response = await client.PostAsync(path, form);

        await AssertProblemAsync(response, HttpStatusCode.RequestEntityTooLarge, path);
        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [InlineData("application/pdf", "jpeg")]
    [InlineData("application/octet-stream", "png")]
    [InlineData("image/jpeg", "png")]
    [InlineData("image/png", "jpeg")]
    [InlineData("image/jpeg", "invalid")]
    [InlineData("image/png", "truncated")]
    public async Task Post_WithUnsupportedOrMismatchedContent_ReturnsUnsupportedMediaType(string contentType, string imageKind)
    {
        var handler = SuccessfulHandler();
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: true);
        using var form = PhotoForm(ImageBytes(imageKind), contentType);
        var path = Path(Guid.NewGuid());

        using var response = await client.PostAsync(path, form);

        await AssertProblemAsync(response, HttpStatusCode.UnsupportedMediaType, path);
        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [InlineData(403)]
    [InlineData(422)]
    [InlineData(502)]
    public async Task Post_WhenCommandFails_ReturnsStandardProblemDetails(int status)
    {
        IApplicationError error = status switch
        {
            403 => new Forbidden("Not a thread member."),
            422 => new UnprocessableEntity("The receipt could not be read."),
            _ => new BadGateway("OCR service is unavailable.")
        };
        var handler = new StubHandler(ApplicationResult<ExpenseReceiptDraftResponseDto>.Failure(error));
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: true);
        using var form = PhotoForm(ImageBytes("jpeg"), "image/jpeg");
        var threadId = Guid.NewGuid();
        var path = Path(threadId);

        using var response = await client.PostAsync(path, form);

        await AssertProblemAsync(response, (HttpStatusCode)status, path);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(((HttpStatusCode)status).ToString(), body.RootElement.GetProperty("title").GetString());
        Assert.Equal(error.Message, body.RootElement.GetProperty("detail").GetString());
        Assert.False(body.RootElement.TryGetProperty("items", out _));
        Assert.Equal(threadId, handler.Request?.ThreadId);
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task Post_WhenRequestIsCanceled_PropagatesCancellationToCommand()
    {
        var handler = SuccessfulHandler(waitForCancellation: true);
        await using var app = await StartAppAsync(handler);
        using var client = CreateClient(app, authenticated: true);
        using var form = PhotoForm(ImageBytes("jpeg"), "image/jpeg");
        using var cancellation = new CancellationTokenSource();

        var response = client.PostAsync(Path(Guid.NewGuid()), form, cancellation.Token);
        await handler.Entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => response);
        await handler.Canceled.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(handler.CancellationToken.IsCancellationRequested);
        Assert.Equal(1, handler.Calls);
    }

    private static string Path(Guid threadId) => $"/api/threads/{threadId}/expenses/receipt-draft";

    private static StubHandler SuccessfulHandler(bool waitForCancellation = false) => new(
        ApplicationResult<ExpenseReceiptDraftResponseDto>.Success(new(Guid.NewGuid(), null, null, null, [])),
        waitForCancellation);

    private static byte[] ImageBytes(string imageKind) => imageKind switch
    {
        "jpeg" => [0xFF, 0xD8, 0xFF, 0xE0, 0x01],
        "png" => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x01],
        "truncated" => [0x89, 0x50, 0x4E],
        _ => [0x01, 0x02, 0x03]
    };

    private static MultipartFormDataContent PhotoForm(byte[] bytes, string contentType)
    {
        var form = new MultipartFormDataContent();
        AddPhoto(form, bytes, contentType, "receiptPhoto");
        return form;
    }

    private static void AddPhoto(MultipartFormDataContent form, byte[] bytes, string contentType, string fieldName)
    {
        var content = new ByteArrayContent(bytes);
        content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        form.Add(content, fieldName, "receipt-photo");
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string path)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal((int)status, body.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(path, body.RootElement.GetProperty("instance").GetString());
        Assert.False(string.IsNullOrWhiteSpace(body.RootElement.GetProperty("title").GetString()));
    }

    private static async Task<WebApplication> StartAppAsync(StubHandler handler)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(ExpensesController).Assembly.FullName,
            Args = []
        });
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        builder.Services.AddControllers().AddApplicationPart(typeof(ExpensesController).Assembly);
        builder.Services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(ExpensesController).Assembly));
        builder.Services.AddSingleton<IRequestHandler<ParseExpenseReceiptCommand, ApplicationResult<ExpenseReceiptDraftResponseDto>>>(handler);
        builder.Services.AddAuthentication("Test").AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>("Test", _ => { });
        builder.Services.AddAuthorization();
        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        await app.StartAsync();
        return app;
    }

    private static HttpClient CreateClient(WebApplication app, bool authenticated)
    {
        var client = new HttpClient { BaseAddress = new Uri(Assert.Single(app.Urls)) };
        if (authenticated)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "test-access-token");
        return client;
    }

    private sealed class StubHandler(ApplicationResult<ExpenseReceiptDraftResponseDto> result, bool waitForCancellation = false)
        : IRequestHandler<ParseExpenseReceiptCommand, ApplicationResult<ExpenseReceiptDraftResponseDto>>
    {
        public int Calls { get; private set; }
        public ParseExpenseReceiptCommand? Request { get; private set; }
        public CancellationToken CancellationToken { get; private set; }
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Canceled { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public async Task<ApplicationResult<ExpenseReceiptDraftResponseDto>> Handle(ParseExpenseReceiptCommand request, CancellationToken cancellationToken)
        {
            Calls++;
            Request = request;
            CancellationToken = cancellationToken;
            Entered.TrySetResult();
            if (waitForCancellation)
            {
                try
                {
                    await Task.Delay(Timeout.Infinite, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    Canceled.TrySetResult();
                    throw;
                }
            }
            return result;
        }
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (Request.Headers.Authorization != "Bearer test-access-token")
                return Task.FromResult(AuthenticateResult.NoResult());

            var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())], Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
        }
    }
}
