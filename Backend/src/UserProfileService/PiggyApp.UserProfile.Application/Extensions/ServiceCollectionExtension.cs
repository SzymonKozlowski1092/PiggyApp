using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Shared.Abstractions.Communication.UserProfileService.Services;
using PiggyApp.Shared.Abstractions.Services.Currencies.Services;
using PiggyApp.Shared.Utils.Application.Behaviors;
using PiggyApp.UserProfile.Application.Currencies;
using PiggyApp.UserProfile.Application.Profiles;

namespace PiggyApp.UserProfile.Application.Extensions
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
            services.AddScoped<IProfileService, ModuleProfileService>();
            services.AddScoped<ICurrencyCatalog, ModuleCurrencyCatalog>();

            return services;
        }
    }
}
