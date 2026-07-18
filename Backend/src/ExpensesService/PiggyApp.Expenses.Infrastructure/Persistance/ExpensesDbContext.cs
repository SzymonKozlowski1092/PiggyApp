using Microsoft.EntityFrameworkCore;

namespace PiggyApp.Expenses.Infrastructure.Persistance
{
    internal class ExpensesDbContext(DbContextOptions<ExpensesDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ExpensesDbContext).Assembly);
        }
    }
}
