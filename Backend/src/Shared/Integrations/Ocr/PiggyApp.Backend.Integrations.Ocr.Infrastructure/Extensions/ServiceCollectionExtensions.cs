using Azure;
using Azure.AI.DocumentIntelligence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PiggyApp.Backend.Integrations.Ocr.Abstractions.Services;
using PiggyApp.Backend.Integrations.Ocr.Infrastructure.Configuration;
using PiggyApp.Backend.Integrations.Ocr.Infrastructure.Services;

namespace PiggyApp.Backend.Integrations.Ocr.Infrastructure.Extensions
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
                .Validate(options => Uri.TryCreate(options.Endpoint, UriKind.Absolute, out var endpoint)
                    && endpoint.Scheme == Uri.UriSchemeHttps,
                    "Ocr:Endpoint must be an absolute HTTPS URI.")
                .Validate(options => !string.IsNullOrWhiteSpace(options.ApiKey),
                    "Ocr:ApiKey is required.")
                .ValidateOnStart();

            services.AddSingleton(provider =>
            {
                var options = provider.GetRequiredService<IOptions<OcrOptions>>().Value;
                return new DocumentIntelligenceClient(
                    new Uri(options.Endpoint), new AzureKeyCredential(options.ApiKey));
            });
            services.AddScoped<IReceiptParser, AzureReceiptParser>();

            return services;
        }
    }
}
