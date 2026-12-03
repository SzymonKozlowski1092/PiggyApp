using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Extensions
{
    public static class ThreadsPersistenceExtensions
    {
        public static IServiceCollection AddThreadsPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddDbContext<ThreadsDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("PiggyApp"), sql =>
                {
                    sql.MigrationsHistoryTable("__EFMigrationsHistory", ThreadsDbContext.Schema);
                    sql.EnableRetryOnFailure();
                }));
        }
    }
}
