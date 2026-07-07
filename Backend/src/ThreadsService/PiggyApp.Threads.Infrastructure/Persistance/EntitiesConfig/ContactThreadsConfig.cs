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
                        $"[{nameof(ContactThread.UserHigherId)}] <> [{nameof(ContactThread.UserLowerId)}]");
                });

            builder.Property(x => x.UserHigherId)
                .IsRequired();

            builder.Property(x => x.UserLowerId)
                .IsRequired();

            builder.OwnsOne(x => x.CustomNameForHigherUser, nameBuilder =>
            {
                nameBuilder.Property(name => name.Value)
                    .HasColumnName(nameof(ContactThread.CustomNameForHigherUser))
                    .HasMaxLength(ContactName.MaxLength)
                    .IsRequired(false);
            });

            builder.Navigation(x => x.CustomNameForHigherUser)
                .IsRequired(false);

            builder.OwnsOne(x => x.CustomNameForLowerUser, nameBuilder =>
            {
                nameBuilder.Property(name => name.Value)
                    .HasColumnName(nameof(ContactThread.CustomNameForLowerUser))
                    .HasMaxLength(ContactName.MaxLength)
                    .IsRequired(false);
            });

            builder.Navigation(x => x.CustomNameForLowerUser)
                .IsRequired(false);

            builder.HasIndex(x => new { x.UserHigherId, x.UserLowerId })
                .IsUnique();
        }
    }
}
