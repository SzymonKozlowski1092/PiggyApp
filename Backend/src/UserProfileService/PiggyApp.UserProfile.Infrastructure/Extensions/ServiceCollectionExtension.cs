using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PiggyApp.UserProfile.Application.Abstractions.Persistence;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;
using PiggyApp.UserProfile.Infrastructure.Repositories;

namespace PiggyApp.UserProfile.Infrastructure.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
        {
            builder.Services.AddUserProfilePersistence(builder.Configuration);

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IPersonsRepository, PersonsRepository>();
            builder.Services.AddScoped<IProfilesRepository, ProfilesRepository>();
            builder.Services.AddScoped<IUserPreferencesRepository, UserPreferencesRepository>();
            builder.Services.AddScoped<ILanguagesRepository, LanguagesRepository>();
            builder.Services.AddScoped<ICurrenciesRepository, CurrenciesRepository>();
            
            return builder;
        }
    }
}
