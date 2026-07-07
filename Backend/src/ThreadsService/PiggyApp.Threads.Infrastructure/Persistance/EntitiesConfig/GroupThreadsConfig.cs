using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class GroupThreadsConfig : IEntityTypeConfiguration<GroupThread>
    {
        public void Configure(EntityTypeBuilder<GroupThread> builder)
        {
            builder.ToTable(
                "GroupThreads",
                tableBuilder => tableBuilder.Property(thread => thread.Id)
                    .HasColumnName("ThreadId"));

            builder.OwnsOne(x => x.Name, nameBuilder =>
            {
                nameBuilder.Property(name => name.Value)
                    .HasColumnName(nameof(GroupThread.Name))
                    .HasMaxLength(GroupThreadName.MaxLength)
                    .IsRequired();
            });

            builder.Navigation(x => x.Name)
                .IsRequired();

            builder.Property(x => x.AvatarUrl)
                .HasConversion(
                    avatarUrl => avatarUrl == null ? null : avatarUrl.Value,
                    value => value == null ? null : AvatarUrl.Create(value).Value!)
                .HasColumnName(nameof(GroupThread.AvatarUrl))
                .HasMaxLength(AvatarUrl.MaxLength)
                .IsRequired(false);

            builder.Navigation(x => x.Members)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
