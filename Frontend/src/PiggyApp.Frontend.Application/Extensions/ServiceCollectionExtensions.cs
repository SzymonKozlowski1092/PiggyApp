using Microsoft.Extensions.DependencyInjection;

namespace PiggyApp.Frontend.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(ServiceCollectionExtensions).Assembly;
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
            });

            services.AddAutoMapper(cfg => cfg.AddMaps(assembly));

            return services;
        }
    }
}
