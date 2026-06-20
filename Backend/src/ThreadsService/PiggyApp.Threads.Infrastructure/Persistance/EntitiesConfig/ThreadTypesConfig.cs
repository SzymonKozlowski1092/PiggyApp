using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ThreadTypesConfig : IEntityTypeConfiguration<ThreadType>
    {
        private static List<ThreadType> SeedData() => new()
        {
            ThreadType.CreateSeed(
                ThreadTypeConstants.GroupId,
                ThreadTypeConstants.GroupCode,
                ThreadTypeConstants.GroupName,
                25,
                15),

            ThreadType.CreateSeed(
                ThreadTypeConstants.ContactId,
                ThreadTypeConstants.ContactCode,
                ThreadTypeConstants.ContactName,
                1,
                15),
        };

        public void Configure(EntityTypeBuilder<ThreadType> builder)
        {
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

            builder.Property(x => x.InviteCodeMaxUses)
                .IsRequired();

            builder.Property(x => x.InviteCodeLifetimeMinutes)
                .IsRequired();

            builder.HasData(SeedData());
        }
    }
}
