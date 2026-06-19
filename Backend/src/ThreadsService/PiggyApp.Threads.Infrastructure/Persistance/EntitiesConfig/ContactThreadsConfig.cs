using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ContactThreadsConfig : IEntityTypeConfiguration<ContactThread>
    {
        public void Configure(EntityTypeBuilder<ContactThread> builder)
        {
            builder.ToTable(
                "ContactThreads",
                tableBuilder =>
                {
                    tableBuilder.Property(thread => thread.Id)
                        .HasColumnName("ThreadId");
                    tableBuilder.HasCheckConstraint(
                        "CK_ContactThreads_DistinctUsers",
                        "[UserHigherId] <> [UserLowerId]");
                });

            builder.Property(x => x.UserHigherId)
                .IsRequired();

            builder.Property(x => x.UserLowerId)
                .IsRequired();

            builder.Property(x => x.CustomNameForHigherUser)
                .HasConversion(
                    name => name == null ? null : name.Value,
                    value => value == null ? null : ContactName.Create(value).Value!)
                .HasMaxLength(ContactName.MaxLength)
                .IsRequired(false);

            builder.Property(x => x.CustomNameForLowerUser)
                .HasConversion(
                    name => name == null ? null : name.Value,
                    value => value == null ? null : ContactName.Create(value).Value!)
                .HasMaxLength(ContactName.MaxLength)
                .IsRequired(false);

            builder.HasIndex(x => new { x.UserHigherId, x.UserLowerId })
                .IsUnique();
        }
    }
}
