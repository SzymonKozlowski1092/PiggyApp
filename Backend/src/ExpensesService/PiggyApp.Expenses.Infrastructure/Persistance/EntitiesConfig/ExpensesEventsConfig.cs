using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseEvent;

namespace PiggyApp.Expenses.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ExpensesEventsConfig : IEntityTypeConfiguration<ExpenseEvent>
    {
        public void Configure(EntityTypeBuilder<ExpenseEvent> builder)
        {
            builder.ToTable("ExpensesEvents");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.ThreadId)
                .IsRequired();

            builder.Property(x => x.ExpenseId)
                .IsRequired();

            builder.Property(x => x.Code)
                .HasConversion(
                    code => code.Value,
                    value => ExpenseEventCode.Create(value).Value!)
                .HasColumnName("Code")
                .HasMaxLength(ExpenseEventCode.MaxLength)
                .IsRequired();

            builder.Property(x => x.Name)
                .HasConversion(
                    name => name.Value,
                    value => ExpenseEventName.Create(value).Value!)
                .HasColumnName("Name")
                .HasMaxLength(ExpenseEventName.MaxLength)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasConversion(
                    descryption => descryption.Value,
                    value => ExpenseEventDescryption.Create(value).Value!)
                .HasColumnName("Description")
                .HasMaxLength(ExpenseEventDescryption.MaxLength)
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}
