using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ThreadMembersConfig : IEntityTypeConfiguration<ThreadMember>
    {
        public void Configure(EntityTypeBuilder<ThreadMember> builder)
        {
            builder.ToTable("ThreadMembers");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.OwnsOne(x => x.DisplayName, displayNameBuilder =>
            {
                displayNameBuilder.Property(displayName => displayName.Value)
                    .HasColumnName(nameof(ThreadMember.DisplayName))
                    .HasMaxLength(ThreadMemberDisplayName.MaxLength)
                    .IsRequired();
            });

            builder.Navigation(x => x.DisplayName)
                .IsRequired();

            builder.Property(x => x.JoinedAt)
                .IsRequired();

            builder.Property(x => x.LeftAt)
                .IsRequired(false);

            builder.Property(x => x.DeletedAt)
                .IsRequired(false);

            builder.Property(x => x.RoleId)
                .IsRequired();

            builder.Property(x => x.ThreadId)
                .IsRequired();

            builder.Property(x => x.ProfileId)
                .IsRequired(false);

            builder.HasIndex(x => x.RoleId);

            builder.HasIndex(x => x.ThreadId);

            builder.HasIndex(x => x.ProfileId);

            builder.HasIndex(x => new { x.ProfileId, x.ThreadId })
                .IsUnique()
                .HasFilter("[ProfileId] IS NOT NULL");

            builder.HasOne(x => x.Role)
                .WithMany()
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Domain.Entities.Thread>()
                .WithMany(x => x.Members)
                .HasForeignKey(x => x.ThreadId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
