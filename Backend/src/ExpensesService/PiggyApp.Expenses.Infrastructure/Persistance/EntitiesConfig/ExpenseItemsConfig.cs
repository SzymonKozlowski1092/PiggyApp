using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem;

namespace PiggyApp.Expenses.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ExpenseItemsConfig : IEntityTypeConfiguration<ExpenseItem>
    {
        public void Configure(EntityTypeBuilder<ExpenseItem> builder)
        {
            builder.ToTable("ExpenseItems", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint("CK_ExpenseItems_Position", "[Position] >= 0");
                tableBuilder.HasCheckConstraint("CK_ExpenseItems_UnitCost", "[UnitCostOriginalCurrency] > 0");
                tableBuilder.HasCheckConstraint("CK_ExpenseItems_Quantity", "[Quantity] > 0");
                tableBuilder.HasCheckConstraint("CK_ExpenseItems_LineTotalOriginal", "[LineTotalOriginalCurrency] > 0");
                tableBuilder.HasCheckConstraint("CK_ExpenseItems_LineTotalThread", "[LineTotalThreadCurrency] > 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.ExpenseId)
                .IsRequired();

            builder.Property(x => x.Position)
                .IsRequired();

            builder.Property(x => x.Name)
                .HasConversion(
                    name => name.Value,
                    value => ExpenseItemName.Create(value).Value!)
                .HasColumnName("Name")
                .HasMaxLength(ExpenseItemName.MaxLength)
                .IsRequired();

            builder.Property(x => x.UnitCostOriginalCurrency)
                .HasPrecision(19, 4)
                .IsRequired();

            builder.Property(x => x.Quantity)
                .HasConversion(
                    quantity => quantity.Value,
                    value => Quantity.Create(value).Value!)
                .HasColumnName("Quantity")
                .HasPrecision(14, Quantity.Scale)
                .IsRequired();

            builder.Property(x => x.LineTotalOriginalCurrency)
                .HasPrecision(19, 4)
                .IsRequired();

            builder.Property(x => x.LineTotalThreadCurrency)
                .HasPrecision(19, 4)
                .IsRequired();

            builder.Property(x => x.SplitMethodId)
                .IsRequired();

            builder.HasIndex(x => new { x.ExpenseId, x.Position })
                .IsUnique();

            builder.HasOne<SplitMethod>()
                .WithMany()
                .HasForeignKey(x => x.SplitMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Allocations)
                .WithOne()
                .HasForeignKey(x => x.ExpenseItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Allocations)
                .HasField("_allocations")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
