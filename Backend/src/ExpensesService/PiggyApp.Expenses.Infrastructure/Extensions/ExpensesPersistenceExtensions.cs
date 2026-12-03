using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Expenses.Infrastructure.Persistance;

namespace PiggyApp.Expenses.Infrastructure.Extensions
{
    public static class ExpensesPersistenceExtensions
    {
        public static IServiceCollection AddExpensesPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddDbContext<ExpensesDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("PiggyApp"), sql =>
                {
                    sql.MigrationsHistoryTable("__EFMigrationsHistory", ExpensesDbContext.Schema);
                    sql.EnableRetryOnFailure();
                }));
        }
    }
}
