using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Identity.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Extensions
{
    public static class IdentityPersistenceExtensions
    {
        public static IServiceCollection AddIdentityPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddDbContext<IdentityDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("PiggyApp"), sql =>
                {
                    sql.MigrationsHistoryTable("__EFMigrationsHistory", IdentityDbContext.Schema);
                    sql.EnableRetryOnFailure();
                }));
        }
    }
}
