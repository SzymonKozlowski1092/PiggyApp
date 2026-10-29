using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
using PiggyApp.Shared.Utils.Infrastructure.Services;

namespace PiggyApp.Shared.Utils.Infrastructure.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddSharedInfrastructure(this IServiceCollection services)
        {
            services.AddTransient<IDateTimeProvider, DateTimeProvider>();

            return services;
        }
    }
}
