using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ExpensePayersConfig : IEntityTypeConfiguration<ExpensePayer>
    {
        public void Configure(EntityTypeBuilder<ExpensePayer> builder)
        {
            builder.ToTable("ExpensePayers", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_ExpensePayers_OriginalAmount",
                    "[AmountPaidOriginalCurrency] > 0");
                tableBuilder.HasCheckConstraint(
                    "CK_ExpensePayers_ThreadAmount",
                    "[AmountPaidThreadCurrency] >= 0");
            });

            builder.HasKey(x => new { x.ExpenseId, x.ThreadMemberId });

            builder.Property(x => x.ExpenseId)
                .IsRequired();

            builder.Property(x => x.ThreadMemberId)
                .IsRequired();

            builder.Property(x => x.AmountPaidOriginalCurrency)
                .HasPrecision(19, 4)
                .IsRequired();

            builder.Property(x => x.AmountPaidThreadCurrency)
                .HasPrecision(19, 4)
                .IsRequired();

            builder.HasIndex(x => x.ThreadMemberId);
        }
    }
}
