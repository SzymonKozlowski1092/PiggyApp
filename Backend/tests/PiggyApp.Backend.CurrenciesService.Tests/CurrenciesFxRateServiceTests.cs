using System.Net;
using System.Text;
using System.Text.Json;
using PiggyApp.Backend.CurrenciesService.Services;
using Xunit;

namespace PiggyApp.Backend.CurrenciesService.Tests;

public sealed class CurrenciesFxRateServiceTests
{
    private static readonly Uri BaseAddress = new("https://api.frankfurter.dev/v2/");
    private const string ValidRate =
        """{"date":"2026-09-17","base":"EUR","quote":"PLN","rate":4.2678901234567890123456789012}""";

    [Fact]
    public async Task GetCurrencyFxRateAsync_NormalizesRequestAndPreservesProviderDateAndPrecision()
    {
        using var client = CreateClient((request, _) =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal(new Uri(BaseAddress, "rate/EUR/PLN"), request.RequestUri);
            return Task.FromResult(JsonResponse(ValidRate));
        });
        var service = new CurrenciesFxRateService(client);

        var result = await service.GetCurrencyFxRateAsync(" eur ", " pLn ");

        Assert.Equal("EUR", result.CurrencyIsoCodeFrom);
        Assert.Equal("PLN", result.CurrencyIsoCodeTo);
        Assert.Equal(4.2678901234567890123456789012m, result.FxRate);
        Assert.Equal(new DateOnly(2026, 9, 17), result.Date);
    }

    [Fact]
    public async Task GetCurrencyFxRatesAsync_MapsEveryQuoteAndItsOwnPublicationDate()
    {
        using var client = CreateClient((request, _) =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal(new Uri(BaseAddress, "rates?base=EUR"), request.RequestUri);
            return Task.FromResult(JsonResponse("""
                [
                  {"date":"2026-09-17","base":"EUR","quote":"PLN","rate":4.26},
                  {"date":"2026-09-16","base":"EUR","quote":"USD","rate":1.1790123456789012345678901234}
                ]
                """));
        });
        var service = new CurrenciesFxRateService(client);

        var result = (await service.GetCurrencyFxRatesAsync(" eur ")).ToArray();

        Assert.Equal(2, result.Length);
        var pln = Assert.Single(result, row => row.CurrencyIsoCodeTo == "PLN");
        Assert.Equal("EUR", pln.CurrencyIsoCodeFrom);
        Assert.Equal(4.26m, pln.FxRate);
        Assert.Equal(new DateOnly(2026, 9, 17), pln.Date);
        var usd = Assert.Single(result, row => row.CurrencyIsoCodeTo == "USD");
        Assert.Equal("EUR", usd.CurrencyIsoCodeFrom);
        Assert.Equal(1.1790123456789012345678901234m, usd.FxRate);
        Assert.Equal(new DateOnly(2026, 9, 16), usd.Date);
    }

    [Fact]
    public async Task GetCurrencyFxRateAsync_ForSameCurrency_StillQueriesProvider()
    {
        var requests = 0;
        using var client = CreateClient((request, _) =>
        {
            requests++;
            Assert.Equal(new Uri(BaseAddress, "rate/EUR/EUR"), request.RequestUri);
            return Task.FromResult(JsonResponse(
                """{"date":"2026-09-17","base":"EUR","quote":"EUR","rate":1}"""));
        });
        var service = new CurrenciesFxRateService(client);

        var result = await service.GetCurrencyFxRateAsync("EUR", "eur");

        Assert.Equal(1, requests);
        Assert.Equal(1m, result.FxRate);
        Assert.Equal(new DateOnly(2026, 9, 17), result.Date);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("EU")]
    [InlineData("EURO")]
    [InlineData("E1R")]
    [InlineData("E/R")]
    [InlineData("E?R")]
    [InlineData("E R")]
    [InlineData("EÜR")]
    public async Task InvalidCurrencyCodes_FailBeforeSendingRequest(string code)
    {
        using var client = CreateClient((_, _) => throw new InvalidOperationException("No request expected."));
        var service = new CurrenciesFxRateService(client);

        await Assert.ThrowsAsync<ArgumentException>(() => service.GetCurrencyFxRateAsync(code, "PLN"));
        await Assert.ThrowsAsync<ArgumentException>(() => service.GetCurrencyFxRateAsync("EUR", code));
        await Assert.ThrowsAsync<ArgumentException>(() => service.GetCurrencyFxRatesAsync(code));
    }

    [Fact]
    public async Task NullCurrencyCodes_FailBeforeSendingRequest()
    {
        using var client = CreateClient((_, _) => throw new InvalidOperationException("No request expected."));
        var service = new CurrenciesFxRateService(client);

        await Assert.ThrowsAsync<ArgumentNullException>(() => service.GetCurrencyFxRateAsync(null!, "PLN"));
        await Assert.ThrowsAsync<ArgumentNullException>(() => service.GetCurrencyFxRateAsync("EUR", null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => service.GetCurrencyFxRatesAsync(null!));
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task NonSuccessResponses_PreserveHttpStatusCode(HttpStatusCode statusCode)
    {
        using var client = CreateClient((_, _) => Task.FromResult(new HttpResponseMessage(statusCode)
        {
            Content = new StringContent("Provider unavailable")
        }));
        var service = new CurrenciesFxRateService(client);

        var single = await Assert.ThrowsAsync<HttpRequestException>(
            () => service.GetCurrencyFxRateAsync("EUR", "PLN"));
        var all = await Assert.ThrowsAsync<HttpRequestException>(
            () => service.GetCurrencyFxRatesAsync("EUR"));

        Assert.Equal(statusCode, single.StatusCode);
        Assert.Equal(statusCode, all.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("not json")]
    [InlineData("{unfinished")]
    public async Task InvalidJsonResponses_AreNotSilentlyAccepted(string body)
    {
        using var client = CreateJsonClient(body);
        var service = new CurrenciesFxRateService(client);

        await Assert.ThrowsAsync<JsonException>(() => service.GetCurrencyFxRateAsync("EUR", "PLN"));
        await Assert.ThrowsAsync<JsonException>(() => service.GetCurrencyFxRatesAsync("EUR"));
    }

    [Theory]
    [InlineData("""{"base":"EUR","quote":"PLN","rate":4.26}""")]
    [InlineData("""{"date":"0001-01-01","base":"EUR","quote":"PLN","rate":4.26}""")]
    [InlineData("""{"date":"2026-09-17","quote":"PLN","rate":4.26}""")]
    [InlineData("""{"date":"2026-09-17","base":"EUR","rate":4.26}""")]
    [InlineData("""{"date":"2026-09-17","base":"EU1","quote":"PLN","rate":4.26}""")]
    [InlineData("""{"date":"2026-09-17","base":"USD","quote":"PLN","rate":4.26}""")]
    [InlineData("""{"date":"2026-09-17","base":"EUR","quote":"USD","rate":4.26}""")]
    [InlineData("""{"date":"2026-09-17","base":"EUR","quote":"PŁN","rate":4.26}""")]
    [InlineData("""{"date":"2026-09-17","base":"EUR","quote":"PLN"}""")]
    [InlineData("""{"date":"2026-09-17","base":"EUR","quote":"PLN","rate":0}""")]
    [InlineData("""{"date":"2026-09-17","base":"EUR","quote":"PLN","rate":-4.26}""")]
    public async Task GetCurrencyFxRateAsync_RejectsInvalidProviderData(string body)
    {
        using var client = CreateJsonClient(body);
        var service = new CurrenciesFxRateService(client);

        await Assert.ThrowsAsync<InvalidDataException>(() => service.GetCurrencyFxRateAsync("EUR", "PLN"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("2026-02-30")]
    [InlineData("17/09/2026")]
    public async Task MalformedProviderDate_ThrowsJsonException(string date)
    {
        var body = $$"""{"date":"{{date}}","base":"EUR","quote":"PLN","rate":4.26}""";
        using var singleClient = CreateJsonClient(body);
        using var collectionClient = CreateJsonClient($"[{body}]");

        await Assert.ThrowsAsync<JsonException>(
            () => new CurrenciesFxRateService(singleClient).GetCurrencyFxRateAsync("EUR", "PLN"));
        await Assert.ThrowsAsync<JsonException>(
            () => new CurrenciesFxRateService(collectionClient).GetCurrencyFxRatesAsync("EUR"));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("[null]")]
    [InlineData("""[{"date":"2026-09-17","base":"USD","quote":"PLN","rate":4.26}]""")]
    [InlineData("""[{"date":"2026-09-17","base":"EUR","quote":"PLN","rate":0}]""")]
    [InlineData("""[{"date":"2026-09-17","base":"EUR","quote":"PLN","rate":4.26},{"date":"2026-09-16","base":"EUR","quote":"PLN","rate":4.25}]""")]
    [InlineData("""[{"date":"2026-09-17","base":"EUR","quote":"EUR","rate":1.1}]""")]
    public async Task GetCurrencyFxRatesAsync_RejectsInvalidCollections(string body)
    {
        using var client = CreateJsonClient(body);
        var service = new CurrenciesFxRateService(client);

        await Assert.ThrowsAsync<InvalidDataException>(() => service.GetCurrencyFxRatesAsync("EUR"));
    }

    [Fact]
    public async Task GetCurrencyFxRateAsync_RejectsNonUnitSameCurrencyRate()
    {
        using var client = CreateJsonClient(
            """{"date":"2026-09-17","base":"EUR","quote":"EUR","rate":1.01}""");
        var service = new CurrenciesFxRateService(client);

        await Assert.ThrowsAsync<InvalidDataException>(() => service.GetCurrencyFxRateAsync("EUR", "EUR"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Cancellation_IsForwardedToTheInFlightRequest(bool collection)
    {
        using var cts = new CancellationTokenSource();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var client = CreateClient(async (_, token) =>
        {
            Assert.True(token.CanBeCanceled);
            started.SetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            throw new InvalidOperationException("Cancellation should interrupt the request.");
        });
        var service = new CurrenciesFxRateService(client);
        Task request = collection
            ? service.GetCurrencyFxRatesAsync("EUR", cts.Token)
            : service.GetCurrencyFxRateAsync("EUR", "PLN", cts.Token);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));

        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => request.WaitAsync(TimeSpan.FromSeconds(5)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AlreadyCanceledToken_DoesNotReturnAResult(bool collection)
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        using var client = CreateJsonClient(ValidRate);
        var service = new CurrenciesFxRateService(client);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => collection
            ? (Task)service.GetCurrencyFxRatesAsync("EUR", cts.Token)
            : service.GetCurrencyFxRateAsync("EUR", "PLN", cts.Token));
    }

    private static HttpClient CreateJsonClient(string body)
        => CreateClient((_, _) => Task.FromResult(JsonResponse(body)));

    private static HttpClient CreateClient(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
        => new(new StubHttpMessageHandler(send)) { BaseAddress = BaseAddress };

    private static HttpResponseMessage JsonResponse(string body)
        => new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
}
