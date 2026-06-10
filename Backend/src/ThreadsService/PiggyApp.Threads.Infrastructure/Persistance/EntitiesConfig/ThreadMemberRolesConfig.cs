using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ThreadMemberRolesConfig : IEntityTypeConfiguration<ThreadMemberRole>
    {
        public void Configure(EntityTypeBuilder<ThreadMemberRole> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}
