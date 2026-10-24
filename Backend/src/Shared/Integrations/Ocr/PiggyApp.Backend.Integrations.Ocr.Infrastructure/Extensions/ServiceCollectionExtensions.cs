using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Backend.Integrations.Ocr.Infrastructure.Configuration;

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

            return services;
        }
    }
}
