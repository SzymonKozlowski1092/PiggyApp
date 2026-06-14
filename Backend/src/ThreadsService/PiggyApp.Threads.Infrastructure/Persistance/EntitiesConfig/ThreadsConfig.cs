using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ThreadsConfig : IEntityTypeConfiguration<Domain.Entities.Thread>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Thread> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Name)
                .HasConversion(
                    name => name.Value,
                    value => ThreadName.Create(value).Value!)
                .HasColumnName("Name")
                .HasMaxLength(ThreadName.MaxLength)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired();

            builder.Property(x => x.DeletedAt)
                .IsRequired(false);

            builder.Property(x => x.CurrencyCode)
                .HasConversion(
                    currencyCode => currencyCode.Value,
                    value => CurrencyCode.Create(value).Value!)
                .HasColumnName("CurrencyCode")
                .HasMaxLength(CurrencyCode.Length)
                .IsRequired();

            builder.Property(x => x.ThreadTypeId)
                .IsRequired();

            builder.HasIndex(x => x.ThreadTypeId);

            builder.HasOne(x => x.ThreadType)
                .WithMany()
                .HasForeignKey(x => x.ThreadTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(x => x.ThreadMembers)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
