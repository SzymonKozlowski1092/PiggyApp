using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Backend.Shared.Application.Services;
using PiggyApp.Backend.Shared.Application.Services.Abstractions;

namespace PiggyApp.Backend.Shared.Infrastructure.Extensions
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
