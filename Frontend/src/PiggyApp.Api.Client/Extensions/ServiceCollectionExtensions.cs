using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Api.Client.Auth;
using PiggyApp.Application.Abstractions.Auth;

namespace PiggyApp.Api.Client.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApiClients(this IServiceCollection services, string baseUrl)
        {
            services.AddHttpClient<IAuthApiClient, AuthApiClient>(client =>
            {
                client.BaseAddress = new Uri(baseUrl);
            });

            return services;
        }
    }
}
