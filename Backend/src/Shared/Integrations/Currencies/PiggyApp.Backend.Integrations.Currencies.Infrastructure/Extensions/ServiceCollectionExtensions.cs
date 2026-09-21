using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PiggyApp.Backend.Integrations.Currencies.Abstractions.Services;
using PiggyApp.Backend.Integrations.CurrenciesService.Configuration;
using PiggyApp.Backend.Integrations.CurrenciesService.Services;
using PiggyApp.Expenses.Infrastructure.Services.GrpcClients;
using System.Net.Http.Headers;
using UserProfile.Currencies.Grpc;

namespace PiggyApp.Backend.Integrations.CurrenciesService.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddCurrenciesGrpcClient(this IServiceCollection services)
        {
            services.AddGrpcClient<CurrenciesGrpc.CurrenciesGrpcClient>(options =>
            {
                options.Address = new Uri("https://user-profile-api");
            });
            services.AddScoped<ICurrencyCatalog, CurrencyCatalogGrpcClient>();
        }

        public static IHttpClientBuilder AddCurrenciesFxRateService(
            this IServiceCollection services, Action<FrankfurterOptions>? configure = null)
        {
            ArgumentNullException.ThrowIfNull(services);

            var options = services.AddOptions<FrankfurterOptions>()
                .Validate(options => options.BaseAddress is { IsAbsoluteUri: true } address
                    && (address.Scheme == Uri.UriSchemeHttps || address.Scheme == Uri.UriSchemeHttp)
                    && string.IsNullOrEmpty(address.Query)
                    && string.IsNullOrEmpty(address.Fragment),
                    "Frankfurter BaseAddress must be an absolute HTTP(S) URI without a query or fragment.")
                .Validate(options => options.Timeout > TimeSpan.Zero
                    && options.Timeout <= TimeSpan.FromMilliseconds(int.MaxValue),
                    "Frankfurter Timeout must be positive and no greater than Int32.MaxValue milliseconds.")
                .ValidateOnStart();

            if (configure is not null)
            {
                options.Configure(configure);
            }

            return services.AddHttpClient<ICurrenciesFxRateService, CurrenciesFxRateService>((provider, client) =>
            {
                var settings = provider.GetRequiredService<IOptions<FrankfurterOptions>>().Value;
                client.BaseAddress = new Uri(settings.BaseAddress.AbsoluteUri.TrimEnd('/') + "/");
                client.Timeout = settings.Timeout;
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });
        }
    }
}
