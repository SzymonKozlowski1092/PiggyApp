using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.UserProfile.Infrastructure.Extensions
{
    public static class UserProfilePersistenceExtensions
    {
        public static IServiceCollection AddUserProfilePersistence(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddDbContext<UserProfileDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("PiggyApp"), sql =>
                {
                    sql.MigrationsHistoryTable("__EFMigrationsHistory", UserProfileDbContext.Schema);
                    sql.EnableRetryOnFailure();
                }));
        }
    }
}
