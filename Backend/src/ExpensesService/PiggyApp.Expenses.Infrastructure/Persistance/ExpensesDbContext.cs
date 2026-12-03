using Microsoft.EntityFrameworkCore;
using PiggyApp.Shared.Utils.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.ValueObjects.Expense;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseEvent;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem;
using PiggyApp.Expenses.Domain.ValueObjects.SplitMethod;
using PiggyApp.Expenses.Infrastructure.Persistance.Converters;

namespace PiggyApp.Expenses.Infrastructure.Persistance
{
    internal sealed class ExpensesDbContext(DbContextOptions<ExpensesDbContext> options) : DbContext(options)
    {
        internal const string Schema = "expenses";

        public DbSet<Expense> Expenses { get; set; }
        public DbSet<ExpenseItem> ExpenseItems { get; set; }
        public DbSet<ExpensePayer> ExpensePayers { get; set; }
        public DbSet<ExpenseItemAllocation> ExpenseItemAllocations { get; set; }
        public DbSet<ExpenseEvent> ExpenseEvents { get; set; }
        public DbSet<Settlement> Settlements { get; set; }
        public DbSet<SplitMethod> SplitMethods { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.Properties<Amount>()
                .HaveConversion<AmountConverter>()
                .HavePrecision(Amount.Precision, Amount.Scale);

            configurationBuilder.Properties<FxRate>()
                .HaveConversion<FxRateConverter>()
                .HavePrecision(FxRate.Precision, FxRate.Scale);

            configurationBuilder.Properties<Quantity>()
                .HaveConversion<QuantityConverter>()
                .HavePrecision(14, Quantity.Scale);

            configurationBuilder.Properties<SplitWeight>()
                .HaveConversion<SplitWeightConverter>()
                .HavePrecision(9, SplitWeight.Scale);

            configurationBuilder.Properties<CurrencyCode>()
                .HaveConversion<CurrencyCodeConverter>()
                .HaveMaxLength(CurrencyCode.Length);

            configurationBuilder.Properties<ExpenseName>()
                .HaveConversion<ExpenseNameConverter>()
                .HaveMaxLength(ExpenseName.MaxLength);

            configurationBuilder.Properties<ExpenseItemName>()
                .HaveConversion<ExpenseItemNameConverter>()
                .HaveMaxLength(ExpenseItemName.MaxLength);

            configurationBuilder.Properties<ExpenseEventCode>()
                .HaveConversion<ExpenseEventCodeConverter>()
                .HaveMaxLength(ExpenseEventCode.MaxLength);

            configurationBuilder.Properties<ExpenseEventName>()
                .HaveConversion<ExpenseEventNameConverter>()
                .HaveMaxLength(ExpenseEventName.MaxLength);

            configurationBuilder.Properties<ExpenseEventDescryption>()
                .HaveConversion<ExpenseEventDescryptionConverter>()
                .HaveMaxLength(ExpenseEventDescryption.MaxLength);

            configurationBuilder.Properties<SplitMethodName>()
                .HaveConversion<SplitMethodNameConverter>()
                .HaveMaxLength(SplitMethodName.MaxLength);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema(Schema);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ExpensesDbContext).Assembly);
        }
    }
}
