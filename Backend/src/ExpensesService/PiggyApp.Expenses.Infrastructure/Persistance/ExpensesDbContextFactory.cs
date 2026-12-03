using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PiggyApp.Expenses.Infrastructure.Persistance
{
    internal sealed class ExpensesDbContextFactory : IDesignTimeDbContextFactory<ExpensesDbContext>
    {
        public ExpensesDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__PiggyApp")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=PiggyApp;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<ExpensesDbContext>()
                .UseSqlServer(connectionString, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", ExpensesDbContext.Schema))
                .Options;

            return new ExpensesDbContext(options);
        }
    }
}
