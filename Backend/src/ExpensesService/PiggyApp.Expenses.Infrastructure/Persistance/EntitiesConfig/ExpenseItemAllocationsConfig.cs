using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem;

namespace PiggyApp.Expenses.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ExpenseItemAllocationsConfig : IEntityTypeConfiguration<ExpenseItemAllocation>
    {
        public void Configure(EntityTypeBuilder<ExpenseItemAllocation> builder)
        {
            builder.ToTable("ExpenseItemAllocations", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_ExpenseItemAllocations_SplitWeight",
                    "[SplitWeight] > 0");
                tableBuilder.HasCheckConstraint(
                    "CK_ExpenseItemAllocations_OriginalAmount",
                    "[AmountOwedOriginalCurrency] > 0");
                tableBuilder.HasCheckConstraint(
                    "CK_ExpenseItemAllocations_ThreadAmount",
                    "[AmountOwedThreadCurrency] > 0");
            });

            builder.HasKey(x => new { x.ExpenseItemId, x.ThreadMemberId });

            builder.Property(x => x.ExpenseItemId)
                .IsRequired();

            builder.Property(x => x.ThreadMemberId)
                .IsRequired();

            builder.Property(x => x.SplitWeight)
                .HasConversion(
                    splitWeight => splitWeight.Value,
                    value => SplitWeight.Create(value).Value!)
                .HasColumnName("SplitWeight")
                .HasPrecision(9, 6)
                .IsRequired();

            builder.Property(x => x.AmountOwedOriginalCurrency)
                .HasPrecision(19, 4)
                .IsRequired();

            builder.Property(x => x.AmountOwedThreadCurrency)
                .HasPrecision(19, 4)
                .IsRequired();

            builder.HasIndex(x => x.ThreadMemberId);
        }
    }
}
