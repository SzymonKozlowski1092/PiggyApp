using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Expenses.Domain.Entities;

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
                .HasColumnName("Code")
                .IsRequired();

            builder.Property(x => x.Name)
                .HasColumnName("Name")
                .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnName("Description")
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}
