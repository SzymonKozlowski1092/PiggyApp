using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Infrastructure.Api.Auth;

namespace PiggyApp.Identity.API.Client.Extensions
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
