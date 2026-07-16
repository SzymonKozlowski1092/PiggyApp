using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.ValueObjects;
using DomainThread = PiggyApp.Threads.Domain.Entities.Thread;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ThreadsConfig : IEntityTypeConfiguration<DomainThread>
    {
        public void Configure(EntityTypeBuilder<DomainThread> builder)
        {
            builder.ToTable("Threads");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .ValueGeneratedNever();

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

            builder.Navigation(x => x.Members)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
