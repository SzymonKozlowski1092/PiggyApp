using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Backend.Shared.Application.Behaviors;
using PiggyApp.Threads.Application.InviteCodes.CreateInviteCode.Strategies;
using PiggyApp.Threads.Application.InviteCodes.UseInviteCode.Strategies;

namespace PiggyApp.Threads.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(ServiceCollectionExtensions).Assembly;
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
            services.AddAutoMapper(cfg => cfg.AddMaps(assembly));
            services.AddValidatorsFromAssembly(assembly);
            services.AddScoped<IInviteCodeCreationStrategy, GroupInviteCodeCreationStrategy>();
            services.AddScoped<IInviteCodeCreationStrategy, ContactInviteCodeCreationStrategy>();
            services.AddScoped<IInviteCodeUsageStrategy, GroupInviteCodeUsageStrategy>();
            services.AddScoped<IInviteCodeUsageStrategy, ContactInviteCodeUsageStrategy>();
            return services;
        }
    }
}
