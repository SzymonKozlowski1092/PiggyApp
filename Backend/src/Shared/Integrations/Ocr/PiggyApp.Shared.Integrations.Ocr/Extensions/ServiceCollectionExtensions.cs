using Azure;
using Azure.AI.DocumentIntelligence;
using Google.Cloud.Vision.V1;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PiggyApp.Shared.Abstractions.Services.Ocr.Services;
using PiggyApp.Shared.Integrations.Ocr.Configuration;
using PiggyApp.Shared.Integrations.Ocr.Services.Azure;
using PiggyApp.Shared.Integrations.Ocr.Services.Google;

namespace PiggyApp.Shared.Integrations.Ocr.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddOcr(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            services.AddOptions<OcrOptions>()
                .Bind(configuration.GetSection(OcrOptions.SectionName))
                .Validate(options => IsProvider(options, OcrOptions.AzureProvider)
                    || IsProvider(options, OcrOptions.GoogleProvider),
                    "Ocr:Provider must be Azure or Google.")
                .Validate(options => !IsProvider(options, OcrOptions.AzureProvider)
                    || (Uri.TryCreate(options.Endpoint, UriKind.Absolute, out var endpoint)
                        && endpoint.Scheme == Uri.UriSchemeHttps),
                    "Ocr:Endpoint must be an absolute HTTPS URI when Ocr:Provider is Azure.")
                .Validate(options => !IsProvider(options, OcrOptions.AzureProvider)
                    || !string.IsNullOrWhiteSpace(options.ApiKey),
                    "Ocr:ApiKey is required when Ocr:Provider is Azure.")
                .ValidateOnStart();

            services.AddSingleton(provider =>
            {
                var options = provider.GetRequiredService<IOptions<OcrOptions>>().Value;
                return new DocumentIntelligenceClient(
                    new Uri(options.Endpoint), new AzureKeyCredential(options.ApiKey));
            });
            services.AddSingleton(provider =>
            {
                var options = provider.GetRequiredService<IOptions<OcrOptions>>().Value;
                var clientBuilder = new ImageAnnotatorClientBuilder();
                if (!string.IsNullOrWhiteSpace(options.Google.ApiKey))
                    clientBuilder.ApiKey = options.Google.ApiKey;

                // The SDK uses ADC (including GOOGLE_APPLICATION_CREDENTIALS) when no key is supplied.
                return clientBuilder.Build();
            });
            services.AddScoped<AzureReceiptParser>();
            services.AddScoped<GoogleReceiptParser>();
            services.AddScoped<IReceiptParser>(provider =>
            {
                var options = provider.GetRequiredService<IOptions<OcrOptions>>().Value;
                return IsProvider(options, OcrOptions.GoogleProvider)
                    ? provider.GetRequiredService<GoogleReceiptParser>()
                    : provider.GetRequiredService<AzureReceiptParser>();
            });

            return services;
        }

        private static bool IsProvider(OcrOptions options, string provider) =>
            string.Equals(options.Provider, provider, StringComparison.OrdinalIgnoreCase);
    }
}
