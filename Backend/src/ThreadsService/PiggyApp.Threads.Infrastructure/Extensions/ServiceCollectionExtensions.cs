using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;
using PiggyApp.Threads.Infrastructure.Repositories;
using PiggyApp.Threads.Infrastructure.Services.Policies;

namespace PiggyApp.Threads.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
        {
            builder.Services.AddThreadsPersistence(builder.Configuration);

            builder.Services.AddPersistance();
            builder.Services.AddServices();


            return builder;
        }

        private static IServiceCollection AddPersistance(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IGroupThreadRepository, GroupThreadRepository>();
            services.AddScoped<IContactThreadRepository, ContactThreadRepository>();
            services.AddScoped<IThreadRepository, ThreadRepository>();
            services.AddScoped<IThreadTypeRepository, ThreadTypeRepository>();
            services.AddScoped<IInviteCodeRepository, InviteCodeRepository>();

            return services;
        }

        private static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IThreadAuthorizationService, ThreadAuthorizationService>();

            return services;
        }
    }
}
