using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class GroupThreadMemberRolesConfig : IEntityTypeConfiguration<GroupThreadMemberRole>
    {
        private static List<GroupThreadMemberRole> SeedData() => new()
        {
            GroupThreadMemberRole.CreateSeed(
                GroupThreadMemberRoleConstants.OwnerId,
                GroupThreadMemberRoleConstants.OwnerCode,
                GroupThreadMemberRoleConstants.OwnerName),

            GroupThreadMemberRole.CreateSeed(
                GroupThreadMemberRoleConstants.AdminId,
                GroupThreadMemberRoleConstants.AdminCode,
                GroupThreadMemberRoleConstants.AdminName),

            GroupThreadMemberRole.CreateSeed(
                GroupThreadMemberRoleConstants.MemberId,
                GroupThreadMemberRoleConstants.MemberCode,
                GroupThreadMemberRoleConstants.MemberName),
        };

        public void Configure(EntityTypeBuilder<GroupThreadMemberRole> builder)
        {
            builder.ToTable("GroupThreadMemberRoles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(x => x.Name)
                .IsUnique();

            builder.HasData(SeedData());
        }
    }
}
