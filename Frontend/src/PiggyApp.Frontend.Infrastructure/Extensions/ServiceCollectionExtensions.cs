using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Abstractions.Threads.Contacts;
using PiggyApp.Frontend.Application.Abstractions.Threads.Groups;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Person;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Profile;
using PiggyApp.Frontend.Infrastructure.Api.Auth;
using PiggyApp.Frontend.Infrastructure.Api.Common;
using PiggyApp.Frontend.Infrastructure.Api.Threads.Contacts;
using PiggyApp.Frontend.Infrastructure.Api.Threads.Groups;
using PiggyApp.Frontend.Infrastructure.Api.UserProfile.Person;
using PiggyApp.Frontend.Infrastructure.Api.UserProfile.Profile;

namespace PiggyApp.Identity.API.Client.Extensions
{
    public static class ServiceCollectionExtensions
    {
        private static readonly Uri _baseUriAuthService = new Uri("http://10.0.2.2:8081/api/");
        private static readonly Uri _baseUriUserProfileService = new Uri("http://10.0.2.2:8083/api/");
        private static readonly Uri _baseUriThreadsService = new Uri("http://10.0.2.2:8085/api/");

        public static IServiceCollection AddApiClients(this IServiceCollection services)
        {
            services.AddTransient<BearerTokenHandler>();

            services.AddHttpClient<IAuthApiClient, AuthApiClient>(client =>
            {
                client.BaseAddress = _baseUriAuthService;
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

            services.AddHttpClient<IPersonApiClient, PersonApiClient>(client =>
            {
                client.BaseAddress = _baseUriUserProfileService;
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

            services.AddHttpClient<IProfileApiClient, ProfileApiClient>(client =>
            {
                client.BaseAddress = _baseUriUserProfileService;
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

            services.AddHttpClient<IGroupsApiClient, GroupsApiClient>(client =>
            {
                client.BaseAddress = _baseUriThreadsService;
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

            services.AddHttpClient<IContactsApiClient, ContactsApiClient>(client =>
            {
                client.BaseAddress = _baseUriThreadsService;
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

            return services;
        }
    }
}
