using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PiggyApp.Backend.CurrenciesService.Abstractions;
using PiggyApp.Backend.CurrenciesService.Configuration;
using PiggyApp.Backend.CurrenciesService.Extensions;
using PiggyApp.Backend.CurrenciesService.Services;
using Xunit;

namespace PiggyApp.Backend.CurrenciesService.Tests;

public sealed class ServiceCollectionExtensionsTests
{
    [Fact]
    public async Task AddCurrenciesService_ResolvesTypedClientWithDefaultSettings()
    {
        var services = new ServiceCollection();
        HttpClient? configuredClient = null;
        services.AddCurrenciesService()
            .ConfigureHttpClient(client => configuredClient = client)
            .ConfigurePrimaryHttpMessageHandler(() => new StubHttpMessageHandler((request, _) =>
            {
                Assert.Equal(new Uri("https://api.frankfurter.dev/v2/rate/EUR/PLN"), request.RequestUri);
                Assert.Contains(request.Headers.Accept, header => header.MediaType == "application/json");
                return Task.FromResult(ValidResponse());
            }));
        using var provider = services.BuildServiceProvider();

        var service = provider.GetRequiredService<ICurrenciesFxRateService>();
        var result = await service.GetCurrencyFxRateAsync("EUR", "PLN");

        Assert.IsType<CurrenciesFxRateService>(service);
        Assert.NotNull(configuredClient);
        Assert.Equal(new Uri("https://api.frankfurter.dev/v2/"), configuredClient.BaseAddress);
        Assert.Equal(TimeSpan.FromSeconds(30), configuredClient.Timeout);
        Assert.Equal(4.26m, result.FxRate);
    }

    [Theory]
    [InlineData("https://rates.example.test/custom/v2")]
    [InlineData("https://rates.example.test/custom/v2/")]
    public async Task AddCurrenciesService_UsesCustomSettingsAndPreservesApiPath(string baseAddress)
    {
        var services = new ServiceCollection();
        HttpClient? configuredClient = null;
        services.AddCurrenciesService(options =>
            {
                options.BaseAddress = new Uri(baseAddress);
                options.Timeout = TimeSpan.FromSeconds(7);
            })
            .ConfigureHttpClient(client => configuredClient = client)
            .ConfigurePrimaryHttpMessageHandler(() => new StubHttpMessageHandler((request, _) =>
            {
                Assert.Equal(new Uri("https://rates.example.test/custom/v2/rate/EUR/PLN"), request.RequestUri);
                return Task.FromResult(ValidResponse());
            }));
        using var provider = services.BuildServiceProvider();

        await provider.GetRequiredService<ICurrenciesFxRateService>().GetCurrencyFxRateAsync("EUR", "PLN");

        Assert.NotNull(configuredClient);
        Assert.Equal(TimeSpan.FromSeconds(7), configuredClient.Timeout);
    }

    [Theory]
    [InlineData("v2/")]
    [InlineData("ftp://rates.example.test/v2/")]
    [InlineData("https://rates.example.test/v2/?token=example")]
    [InlineData("https://rates.example.test/v2/#fragment")]
    public void AddCurrenciesService_RejectsInvalidBaseAddress(string baseAddress)
    {
        var services = new ServiceCollection();
        services.AddCurrenciesService(options =>
            options.BaseAddress = new Uri(baseAddress, UriKind.RelativeOrAbsolute));
        using var provider = services.BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<ICurrenciesFxRateService>());
    }

    [Fact]
    public void AddCurrenciesService_RejectsNullBaseAddress()
    {
        var services = new ServiceCollection();
        services.AddCurrenciesService(options => options.BaseAddress = null!);
        using var provider = services.BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<ICurrenciesFxRateService>());
    }

    [Theory]
    [InlineData(-1d)]
    [InlineData(0d)]
    [InlineData(2147483648d)]
    public void AddCurrenciesService_RejectsInvalidTimeout(double milliseconds)
    {
        var services = new ServiceCollection();
        services.AddCurrenciesService(options => options.Timeout = TimeSpan.FromMilliseconds(milliseconds));
        using var provider = services.BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<ICurrenciesFxRateService>());
    }

    [Fact]
    public void AddCurrenciesService_AcceptsMaximumHttpClientTimeout()
    {
        var services = new ServiceCollection();
        services.AddCurrenciesService(options => options.Timeout = TimeSpan.FromMilliseconds(int.MaxValue));
        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<ICurrenciesFxRateService>());
        Assert.Equal(TimeSpan.FromMilliseconds(int.MaxValue),
            provider.GetRequiredService<IOptions<FrankfurterOptions>>().Value.Timeout);
    }

    private static HttpResponseMessage ValidResponse()
        => new(HttpStatusCode.OK)
        {
            Content = new StringContent(
                """{"date":"2026-09-17","base":"EUR","quote":"PLN","rate":4.26}""",
                Encoding.UTF8, "application/json")
        };
}
