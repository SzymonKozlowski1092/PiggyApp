using Microsoft.EntityFrameworkCore;

using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Infrastructure.Persistance
{
    internal sealed class ExpensesDbContext(DbContextOptions<ExpensesDbContext> options) : DbContext(options)
    {
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<ExpenseItem> ExpenseItems { get; set; }
        public DbSet<ExpensePayer> ExpensePayers { get; set; }
        public DbSet<ExpenseItemAllocation> ExpenseItemAllocations { get; set; }
        public DbSet<ExpenseEvent> ExpenseEvents { get; set; }
        public DbSet<Settlement> Settlements { get; set; }
        public DbSet<SplitMethod> SplitMethods { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ExpensesDbContext).Assembly);
        }
    }
}
