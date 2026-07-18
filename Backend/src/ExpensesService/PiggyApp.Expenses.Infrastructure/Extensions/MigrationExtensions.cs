using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Expenses.Infrastructure.Persistance;

namespace PiggyApp.Expenses.Infrastructure.Extensions
{
    public static class MigrationExtensions
    {
        public static void ApplyMigrations(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<ExpensesDbContext>();

            dbContext.Database.Migrate();
        }
    }
}
