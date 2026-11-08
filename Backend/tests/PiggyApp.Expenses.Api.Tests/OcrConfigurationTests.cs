using Azure.AI.DocumentIntelligence;
using Google.Cloud.Vision.V1;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using PiggyApp.Shared.Abstractions.Services.Ocr.Services;
using PiggyApp.Shared.Integrations.Ocr.Configuration;
using PiggyApp.Shared.Integrations.Ocr.Extensions;
using PiggyApp.Shared.Integrations.Ocr.Services.Azure;
using PiggyApp.Shared.Integrations.Ocr.Services.Google;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class OcrConfigurationTests
{
    [Fact]
    public async Task DefaultProvider_ResolvesAzureWithoutInitializingGoogle()
    {
        var builder = CreateBuilder("https://ocr.example.test/", "test-api-key");
        builder.Services.AddOcr(builder.Configuration);
        builder.Services.AddSingleton<ImageAnnotatorClient>(_ =>
            throw new InvalidOperationException("The inactive Google client must not be initialized."));
        using var host = builder.Build();

        await host.StartAsync();
        using var scope = host.Services.CreateScope();
        Assert.IsType<AzureReceiptParser>(scope.ServiceProvider.GetRequiredService<IReceiptParser>());
        Assert.Equal("Azure", host.Services.GetRequiredService<IOptions<OcrOptions>>().Value.Provider);
        await host.StopAsync();
    }

    [Theory]
    [InlineData("Google")]
    [InlineData("google")]
    [InlineData("gOoGlE")]
    public async Task GoogleProvider_StartsWithoutAzureSettingsAndResolvesOnlyGoogle(string providerName)
    {
        var builder = CreateBuilder(null, null);
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Ocr:Provider"] = providerName
        });
        builder.Services.AddOcr(builder.Configuration);
        var googleInitializations = 0;
        builder.Services.AddSingleton<ImageAnnotatorClient>(_ =>
        {
            googleInitializations++;
            return new StubImageAnnotatorClient();
        });
        builder.Services.AddSingleton<DocumentIntelligenceClient>(_ =>
            throw new InvalidOperationException("The inactive Azure client must not be initialized."));
        using var host = builder.Build();

        await host.StartAsync();
        Assert.Equal(0, googleInitializations);
        using var firstScope = host.Services.CreateScope();
        using var secondScope = host.Services.CreateScope();
        var firstParser = firstScope.ServiceProvider.GetRequiredService<IReceiptParser>();
        var secondParser = secondScope.ServiceProvider.GetRequiredService<IReceiptParser>();
        Assert.IsType<GoogleReceiptParser>(firstParser);
        Assert.IsType<GoogleReceiptParser>(secondParser);
        Assert.NotSame(firstParser, secondParser);
        Assert.Same(firstParser, firstScope.ServiceProvider.GetRequiredService<IReceiptParser>());
        Assert.Equal(1, googleInitializations);
        await host.StopAsync();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Other")]
    [InlineData("1")]
    public async Task UnknownProvider_FailsAtStartup(string providerName)
    {
        var builder = CreateBuilder("https://ocr.example.test/", "test-api-key");
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Ocr:Provider"] = providerName
        });
        builder.Services.AddOcr(builder.Configuration);
        using var host = builder.Build();

        var exception = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync());
        Assert.Contains("Ocr:Provider must be Azure or Google.", exception.Failures);
    }

    [Fact]
    public async Task EnvironmentVariables_SelectGoogleAndBindItsApiKey()
    {
        var prefix = $"PIGGYAPP_OCR_TEST_{Guid.NewGuid():N}_";
        var providerVariable = prefix + "Ocr__Provider";
        var apiKeyVariable = prefix + "Ocr__Google__ApiKey";
        Environment.SetEnvironmentVariable(providerVariable, "Google");
        Environment.SetEnvironmentVariable(apiKeyVariable, "google-test-api-key");
        try
        {
            var builder = CreateBuilder(null, null);
            builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Ocr:Provider"] = "Azure",
                ["Ocr:Google:ApiKey"] = "fallback-google-api-key"
            });
            builder.Configuration.AddEnvironmentVariables(prefix);
            builder.Services.AddOcr(builder.Configuration);
            using var host = builder.Build();

            await host.StartAsync();
            var options = host.Services.GetRequiredService<IOptions<OcrOptions>>().Value;
            Assert.Equal("Google", options.Provider);
            Assert.Equal("google-test-api-key", options.Google.ApiKey);
            // Building a client with an API key must not try to load local ADC credentials.
            using var scope = host.Services.CreateScope();
            Assert.IsType<GoogleReceiptParser>(scope.ServiceProvider.GetRequiredService<IReceiptParser>());
            await host.StopAsync();
        }
        finally
        {
            Environment.SetEnvironmentVariable(providerVariable, null);
            Environment.SetEnvironmentVariable(apiKeyVariable, null);
        }
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(null, "test-api-key")]
    [InlineData("relative/endpoint", "test-api-key")]
    [InlineData("http://ocr.example.test/", "test-api-key")]
    [InlineData("https://ocr.example.test/", null)]
    [InlineData("https://ocr.example.test/", "   ")]
    public async Task HostStartup_WhenConfigurationIsInvalid_FailsBeforeOcrIsResolved(
        string? endpoint, string? apiKey)
    {
        var builder = CreateBuilder(endpoint, apiKey);
        builder.Services.AddOcr(builder.Configuration);
        using var host = builder.Build();

        await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync());
    }

    [Fact]
    public async Task HostStartup_BindsEnvironmentVariablesAndOverridesEarlierConfiguration()
    {
        var prefix = $"PIGGYAPP_OCR_TEST_{Guid.NewGuid():N}_";
        var endpointVariable = prefix + "Ocr__Endpoint";
        var apiKeyVariable = prefix + "Ocr__ApiKey";
        Environment.SetEnvironmentVariable(endpointVariable, "https://environment-ocr.example.test/");
        Environment.SetEnvironmentVariable(apiKeyVariable, "environment-test-api-key");

        try
        {
            var builder = CreateBuilder("https://fallback-ocr.example.test/", "fallback-test-api-key");
            builder.Configuration.AddEnvironmentVariables(prefix);
            builder.Services.AddOcr(builder.Configuration);
            using var host = builder.Build();

            await host.StartAsync();
            var options = host.Services.GetRequiredService<IOptions<OcrOptions>>().Value;

            Assert.Equal("https://environment-ocr.example.test/", options.Endpoint);
            Assert.Equal("environment-test-api-key", options.ApiKey);
            await host.StopAsync();
        }
        finally
        {
            Environment.SetEnvironmentVariable(endpointVariable, null);
            Environment.SetEnvironmentVariable(apiKeyVariable, null);
        }
    }

    [Fact]
    public async Task SeparateHosts_UseTheirOwnOcrConfiguration()
    {
        var firstBuilder = CreateBuilder("https://first-ocr.example.test/", "first-test-api-key");
        firstBuilder.Services.AddOcr(firstBuilder.Configuration);
        using var firstHost = firstBuilder.Build();

        var secondBuilder = CreateBuilder("https://second-ocr.example.test/", "second-test-api-key");
        secondBuilder.Services.AddOcr(secondBuilder.Configuration);
        using var secondHost = secondBuilder.Build();

        await firstHost.StartAsync();
        await secondHost.StartAsync();
        var firstOptions = firstHost.Services.GetRequiredService<IOptions<OcrOptions>>().Value;
        var secondOptions = secondHost.Services.GetRequiredService<IOptions<OcrOptions>>().Value;

        Assert.Equal("https://first-ocr.example.test/", firstOptions.Endpoint);
        Assert.Equal("first-test-api-key", firstOptions.ApiKey);
        Assert.Equal("https://second-ocr.example.test/", secondOptions.Endpoint);
        Assert.Equal("second-test-api-key", secondOptions.ApiKey);
        await firstHost.StopAsync();
        await secondHost.StopAsync();
    }

    private static HostApplicationBuilder CreateBuilder(string? endpoint, string? apiKey)
    {
        var builder = new HostApplicationBuilder(new HostApplicationBuilderSettings
        {
            DisableDefaults = true
        });
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Ocr:Endpoint"] = endpoint,
            ["Ocr:ApiKey"] = apiKey
        });
        return builder;
    }

    private sealed class StubImageAnnotatorClient : ImageAnnotatorClient
    {
    }
}
