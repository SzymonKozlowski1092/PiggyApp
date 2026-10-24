using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using PiggyApp.Backend.Integrations.Ocr.Infrastructure.Configuration;
using PiggyApp.Backend.Integrations.Ocr.Infrastructure.Extensions;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class OcrConfigurationTests
{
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
}
