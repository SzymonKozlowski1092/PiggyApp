using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ExpensesConfig : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.ToTable("Expenses", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_Expenses_OriginalCurrencyPrecision",
                    "[OriginalCurrencyPrecision] BETWEEN 0 AND 4");
                tableBuilder.HasCheckConstraint(
                    "CK_Expenses_ThreadCurrencyPrecision",
                    "[ThreadCurrencyPrecision] BETWEEN 0 AND 4");
                tableBuilder.HasCheckConstraint(
                    "CK_Expenses_SameCurrencyPrecision",
                    "[OriginalCurrencyCode] <> [ThreadCurrencyCode] OR [OriginalCurrencyPrecision] = [ThreadCurrencyPrecision]");
                tableBuilder.HasCheckConstraint(
                    "CK_Expenses_FxRate_Positive",
                    "[FxRateOriginalToThread] > 0");
                tableBuilder.HasCheckConstraint(
                    "CK_Expenses_TotalOriginal_NonNegative",
                    "[TotalOriginalCurrency] >= 0");
                tableBuilder.HasCheckConstraint(
                    "CK_Expenses_TotalThread_NonNegative",
                    "[TotalThreadCurrency] >= 0");
                tableBuilder.HasCheckConstraint(
                    "CK_Expenses_SameCurrencyRate",
                    "[OriginalCurrencyCode] <> [ThreadCurrencyCode] OR " +
                    "([FxRateOriginalToThread] = 1 AND [TotalOriginalCurrency] = [TotalThreadCurrency])");
                tableBuilder.HasCheckConstraint(
                    "CK_Expenses_UpdatedAt",
                    "[UpdatedAt] >= [CreatedAt]");
                tableBuilder.HasCheckConstraint(
                    "CK_Expenses_DeletedAt",
                    "[DeletedAt] IS NULL OR [DeletedAt] >= [CreatedAt]");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.ThreadId)
                .IsRequired();

            builder.Property(x => x.CreatedByThreadMemberId)
                .IsRequired();

            builder.Property(x => x.Name)
                .HasColumnName("Name")
                .IsRequired();

            builder.Property(x => x.ExpenseDate)
                .IsRequired();

            builder.Property(x => x.OriginalCurrencyCode)
                .HasColumnName("OriginalCurrencyCode")
                .IsRequired();

            builder.Property(x => x.ThreadCurrencyCode)
                .HasColumnName("ThreadCurrencyCode")
                .IsRequired();

            builder.Property(x => x.OriginalCurrencyPrecision)
                .IsRequired();

            builder.Property(x => x.ThreadCurrencyPrecision)
                .IsRequired();

            builder.Property(x => x.FxRateOriginalToThread)
                .IsRequired();

            builder.Property(x => x.TotalOriginalCurrency)
                .IsRequired();

            builder.Property(x => x.TotalThreadCurrency)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired();

            builder.Property(x => x.DeletedAt)
                .IsRequired(false);

            builder.HasIndex(x => new { x.ThreadId, x.ExpenseDate });

            builder.HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.ExpenseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Payers)
                .WithOne()
                .HasForeignKey(x => x.ExpenseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Items)
                .HasField("_items")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Navigation(x => x.Payers)
                .HasField("_payers")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
