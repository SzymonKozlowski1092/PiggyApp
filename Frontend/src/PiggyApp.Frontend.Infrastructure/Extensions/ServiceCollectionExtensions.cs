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

namespace PiggyApp.Frontend.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApiClients(this IServiceCollection services, string apiBaseUrl)
        {
            if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var address) ||
                address.Scheme is not ("http" or "https") || address.UserInfo.Length != 0 ||
                address.Query.Length != 0 || address.Fragment.Length != 0 ||
                address.AbsolutePath is not ("/" or "/api" or "/api/"))
            {
                throw new ArgumentException("Supply an absolute HTTP or HTTPS backend URL, optionally ending in /api/.", nameof(apiBaseUrl));
            }

            var apiAddress = new Uri(address, "/api/");
            Action<HttpClient> configureApiClient = client => client.BaseAddress = apiAddress;

            services.AddTransient<BearerTokenHandler>();
            services.AddSingleton<ISessionRefreshService, SessionRefreshService>();
            // Refresh must bypass BearerTokenHandler to avoid recursive 401 handling.
            services.AddHttpClient(SessionRefreshService.HttpClientName, client =>
            {
                configureApiClient(client);
                client.Timeout = TimeSpan.FromSeconds(10);
            });

            services.AddHttpClient<IAuthApiClient, AuthApiClient>(configureApiClient)
                .AddHttpMessageHandler<BearerTokenHandler>();
            services.AddHttpClient<IPersonApiClient, PersonApiClient>(configureApiClient)
                .AddHttpMessageHandler<BearerTokenHandler>();
            services.AddHttpClient<IProfileApiClient, ProfileApiClient>(configureApiClient)
                .AddHttpMessageHandler<BearerTokenHandler>();
            services.AddHttpClient<IThreadsApiClient, ThreadsApiClient>(configureApiClient)
                .AddHttpMessageHandler<BearerTokenHandler>();
            services.AddHttpClient<IExpensesApiClient, ExpensesApiClient>(configureApiClient)
                .AddHttpMessageHandler<BearerTokenHandler>();
            services.AddHttpClient<IAccountApiClient, AccountApiClient>(configureApiClient)
                .AddHttpMessageHandler<BearerTokenHandler>();
            services.AddHttpClient<IUserPreferencesApiClient, UserPreferencesApiClient>(configureApiClient)
                .AddHttpMessageHandler<BearerTokenHandler>();
            services.AddHttpClient<ICurrenciesApiClient, CurrenciesApiClient>(configureApiClient)
                .AddHttpMessageHandler<BearerTokenHandler>();

            return services;
        }
    }
}
