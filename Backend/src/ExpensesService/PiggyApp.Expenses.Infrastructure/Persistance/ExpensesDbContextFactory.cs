using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PiggyApp.Expenses.Infrastructure.Persistance
{
    internal sealed class ExpensesDbContextFactory : IDesignTimeDbContextFactory<ExpensesDbContext>
    {
        public ExpensesDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__piggyapp-expenses")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=PiggyAppExpensesDesignTime;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<ExpensesDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new ExpensesDbContext(options);
        }
    }
}
