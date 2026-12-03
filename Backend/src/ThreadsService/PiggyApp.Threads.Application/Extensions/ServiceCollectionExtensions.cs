using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Utils.Application.Behaviors;
using PiggyApp.Threads.Application.InviteCodes.CreateInviteCode.Strategies;
using PiggyApp.Threads.Application.InviteCodes.UseInviteCode.Strategies;
using PiggyApp.Threads.Application.Threads;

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
            services.AddScoped<ModuleThreadQueries>();
            services.AddScoped<IThreadClient>(provider => provider.GetRequiredService<ModuleThreadQueries>());
            services.AddScoped<IThreadMemberClient>(provider => provider.GetRequiredService<ModuleThreadQueries>());
            return services;
        }
    }
}
