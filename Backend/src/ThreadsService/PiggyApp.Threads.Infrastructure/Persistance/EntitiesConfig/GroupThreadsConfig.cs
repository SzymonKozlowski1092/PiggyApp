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

            builder.Property(x => x.Name)
                .HasConversion(
                    name => name.Value,
                    value => GroupThreadName.Create(value).Value!)
                .HasColumnName("Name")
                .HasMaxLength(GroupThreadName.MaxLength)
                .IsRequired();

            builder.Property(x => x.AvatarUrl)
                .HasConversion(
                    avatarUrl => avatarUrl == null ? null : avatarUrl.Value,
                    value => value == null ? null : AvatarUrl.Create(value).Value!)
                .HasColumnName("AvatarUrl")
                .HasMaxLength(AvatarUrl.MaxLength)
                .IsRequired(false);

            builder.Navigation(x => x.Members)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
