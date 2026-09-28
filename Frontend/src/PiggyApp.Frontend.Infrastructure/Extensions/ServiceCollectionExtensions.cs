using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Currency;
using PiggyApp.Frontend.Application.Abstractions.Threads;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Person;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Profile;
using PiggyApp.Frontend.Infrastructure.Api.Auth;
using PiggyApp.Frontend.Infrastructure.Api.Expenses;
using PiggyApp.Frontend.Infrastructure.Api.UserProfile.Account;
using PiggyApp.Frontend.Infrastructure.Api.UserProfile.Currency;
using PiggyApp.Frontend.Infrastructure.Api.Common;
using PiggyApp.Frontend.Infrastructure.Api.Threads;
using PiggyApp.Frontend.Infrastructure.Api.UserProfile.Person;
using PiggyApp.Frontend.Infrastructure.Api.UserProfile.Profile;

namespace PiggyApp.Identity.API.Client.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApiClients(this IServiceCollection services, string apiHost = "10.0.2.2")
        {
            var authService = new UriBuilder("http", apiHost, 8081, "api/").Uri;
            var profileService = new UriBuilder("http", apiHost, 8083, "api/").Uri;
            var threadsService = new UriBuilder("http", apiHost, 8085, "api/").Uri;
            var expensesService = new UriBuilder("http", apiHost, 8087, "api/").Uri;
            services.AddTransient<BearerTokenHandler>();
            services.AddSingleton<ISessionRefreshService, SessionRefreshService>();
            // Refresh must bypass BearerTokenHandler to avoid recursive 401 handling.
            services.AddHttpClient(SessionRefreshService.HttpClientName, client =>
            {
                client.BaseAddress = authService;
                client.Timeout = TimeSpan.FromSeconds(10);
            });

            services.AddHttpClient<IAuthApiClient, AuthApiClient>(client =>
            {
                client.BaseAddress = authService;
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

            services.AddHttpClient<IPersonApiClient, PersonApiClient>(client =>
            {
                client.BaseAddress = profileService;
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

            services.AddHttpClient<IProfileApiClient, ProfileApiClient>(client =>
            {
                client.BaseAddress = profileService;
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

            services.AddHttpClient<IThreadsApiClient, ThreadsApiClient>(client =>
            {
                client.BaseAddress = threadsService;
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

            services.AddHttpClient<IExpensesApiClient, ExpensesApiClient>(client =>
            {
                client.BaseAddress = expensesService;
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

            services.AddHttpClient<IAccountApiClient, AccountApiClient>(client => client.BaseAddress = authService)
                .AddHttpMessageHandler<BearerTokenHandler>();
            services.AddHttpClient<IUserPreferencesApiClient, UserPreferencesApiClient>(client => client.BaseAddress = profileService)
                .AddHttpMessageHandler<BearerTokenHandler>();
            services.AddHttpClient<ICurrenciesApiClient, CurrenciesApiClient>(client => client.BaseAddress = profileService)
                .AddHttpMessageHandler<BearerTokenHandler>();

            return services;
        }
    }
}
