using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class GroupThreadMembersConfig : IEntityTypeConfiguration<GroupThreadMember>
    {
        public void Configure(EntityTypeBuilder<GroupThreadMember> builder)
        {
            builder.ToTable("GroupThreadMembers");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.DisplayName)
                .HasConversion(
                    displayName => displayName.Value,
                    value => GroupThreadMemberDisplayName.Create(value).Value!)
                .HasColumnName("DisplayName")
                .HasMaxLength(GroupThreadMemberDisplayName.MaxLength)
                .IsRequired();

            builder.Property(x => x.JoinedAt)
                .IsRequired();

            builder.Property(x => x.LeftAt)
                .IsRequired(false);

            builder.Property(x => x.DeletedAt)
                .IsRequired(false);

            builder.Property(x => x.RoleId)
                .IsRequired();

            builder.Property(x => x.GroupThreadId)
                .IsRequired();

            builder.Property(x => x.ProfileId)
                .IsRequired(false);

            builder.HasIndex(x => x.RoleId);

            builder.HasIndex(x => x.GroupThreadId);

            builder.HasIndex(x => x.ProfileId);

            builder.HasIndex(x => new { x.ProfileId, x.GroupThreadId })
                .IsUnique()
                .HasFilter("[ProfileId] IS NOT NULL");

            builder.HasOne(x => x.Role)
                .WithMany()
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<GroupThread>()
                .WithMany(x => x.Members)
                .HasForeignKey(x => x.GroupThreadId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
