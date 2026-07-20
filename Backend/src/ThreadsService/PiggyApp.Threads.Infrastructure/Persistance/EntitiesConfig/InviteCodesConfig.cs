using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class InviteCodesConfig : IEntityTypeConfiguration<InviteCode>
    {
        public void Configure(EntityTypeBuilder<InviteCode> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Code)
                .HasConversion(
                    code => code.Value,
                    value => InviteCodeValue.Create(value).Value!)
                .HasColumnName("Code")
                .HasMaxLength(InviteCodeValue.Length)
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.UsesCount)
                .IsRequired()
                .IsConcurrencyToken()
                .HasDefaultValue(0);

            builder.Property(x => x.MaxUses)
                .IsRequired();

            builder.Property(x => x.ExpiresAt)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.RevokedAt)
                .IsRequired(false);

            builder.Property(x => x.ThreadTypeId)
                .IsRequired();
            builder.HasIndex(x => x.ThreadTypeId);

            builder.Property(x => x.ThreadId)
                .IsRequired(false);

            builder.HasIndex(x => x.ThreadId);

            builder.Property(x => x.CreatedByProfileId)
                .IsRequired();

            builder.Property(x => x.CurrencyCode)
                .HasConversion(
                    currencyCode => currencyCode == null ? null : currencyCode.Value,
                    value => value == null ? null : CurrencyCode.Create(value).Value!)
                .HasMaxLength(CurrencyCode.Length)
                .IsRequired(false);

            builder.HasOne<Domain.Entities.Thread>()
                .WithMany()
                .HasForeignKey(x => x.ThreadId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ThreadType)
                .WithMany()
                .HasForeignKey(x => x.ThreadTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
