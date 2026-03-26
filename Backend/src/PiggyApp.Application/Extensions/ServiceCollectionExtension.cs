using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace PiggyApp.Application.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(ServiceCollectionExtension).Assembly;
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

            services.AddAutoMapper(cfg => cfg.AddMaps(assembly));

            services.AddValidatorsFromAssembly(assembly);
            
            return services;
        }
    }
}
