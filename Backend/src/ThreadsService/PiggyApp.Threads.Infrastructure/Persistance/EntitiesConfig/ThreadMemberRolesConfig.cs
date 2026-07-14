using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ThreadMemberRolesConfig : IEntityTypeConfiguration<ThreadMemberRole>
    {
        private static List<ThreadMemberRole> SeedData() => new()
        {
            ThreadMemberRole.CreateSeed(
                ThreadMemberRoleConstants.OwnerId,
                ThreadMemberRoleConstants.OwnerCode,
                ThreadMemberRoleConstants.OwnerName),

            ThreadMemberRole.CreateSeed(
                ThreadMemberRoleConstants.AdminId,
                ThreadMemberRoleConstants.AdminCode,
                ThreadMemberRoleConstants.AdminName),

            ThreadMemberRole.CreateSeed(
                ThreadMemberRoleConstants.MemberId,
                ThreadMemberRoleConstants.MemberCode,
                ThreadMemberRoleConstants.MemberName),
        };

        public void Configure(EntityTypeBuilder<ThreadMemberRole> builder)
        {
            builder.ToTable("ThreadMemberRoles");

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

