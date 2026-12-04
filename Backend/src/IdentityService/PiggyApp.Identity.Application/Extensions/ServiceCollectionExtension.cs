using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Identity.Application.Users;
using PiggyApp.Shared.Abstractions.Communication.IdentityService.Services;
using PiggyApp.Shared.Utils.Application.Behaviors;

namespace PiggyApp.Identity.Application.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(ServiceCollectionExtension).Assembly;
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            services.AddAutoMapper(cfg => cfg.AddMaps(assembly));

            services.AddValidatorsFromAssembly(assembly);
            services.AddScoped<IUsersService, IdentityModuleUsers>();
            services.AddScoped<PasswordUpdater>();
            
            return services;
        }
    }
}
