using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class SettlementsConfig : IEntityTypeConfiguration<Settlement>
    {
        public void Configure(EntityTypeBuilder<Settlement> builder)
        {
            builder.ToTable("Settlements", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_Settlements_DifferentMembers",
                    "[FromThreadMemberId] <> [ToThreadMemberId]");
                tableBuilder.HasCheckConstraint(
                    "CK_Settlements_Amount",
                    "[AmountThreadCurrency] > 0");
                tableBuilder.HasCheckConstraint(
                    "CK_Settlements_DeletedAt",
                    "[DeletedAt] IS NULL OR [DeletedAt] >= [CreatedAt]");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.ThreadId)
                .IsRequired();

            builder.Property(x => x.ThreadCurrencyCode)
                .HasConversion(
                    currencyCode => currencyCode.Value,
                    value => CurrencyCode.Create(value).Value!)
                .HasColumnName("ThreadCurrencyCode")
                .HasMaxLength(CurrencyCode.Length)
                .IsRequired();

            builder.Property(x => x.FromThreadMemberId)
                .IsRequired();

            builder.Property(x => x.ToThreadMemberId)
                .IsRequired();

            builder.Property(x => x.RecordedByThreadMemberId)
                .IsRequired();

            builder.Property(x => x.AmountThreadCurrency)
                .HasPrecision(19, 4)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.DeletedAt)
                .IsRequired(false);

            builder.HasIndex(x => new { x.ThreadId, x.CreatedAt });
            builder.HasIndex(x => new { x.ThreadId, x.FromThreadMemberId });
            builder.HasIndex(x => new { x.ThreadId, x.ToThreadMemberId });
        }
    }
}
