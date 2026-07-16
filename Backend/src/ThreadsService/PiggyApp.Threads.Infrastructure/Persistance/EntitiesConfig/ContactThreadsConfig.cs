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
                tableBuilder => tableBuilder.Property(thread => thread.Id)
                    .HasColumnName("ThreadId"));

            builder.Property(x => x.ProfilePairKey)
                .HasConversion(
                    profilePairKey => profilePairKey == null ? null : profilePairKey.Value,
                    value => value == null ? null : ProfilePairKey.Create(value).Value!)
                .HasMaxLength(ProfilePairKey.Length)
                .IsRequired(false);

            builder.HasIndex(x => x.ProfilePairKey)
                .IsUnique()
                .HasFilter("[ProfilePairKey] IS NOT NULL");
        }
    }
}
