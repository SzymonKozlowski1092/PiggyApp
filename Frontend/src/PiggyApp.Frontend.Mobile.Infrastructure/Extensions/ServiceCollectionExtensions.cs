using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Mobile.Infrastructure.Services.Storage;

namespace PiggyApp.Frontend.Mobile.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMobileInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<ISecureStorageService, SecureStorageService>();

            return services;
        }
    }
}
