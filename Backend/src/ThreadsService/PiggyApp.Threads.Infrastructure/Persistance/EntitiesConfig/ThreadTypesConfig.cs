using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class ThreadTypesConfig : IEntityTypeConfiguration<ThreadType>
    {
        public void Configure(EntityTypeBuilder<ThreadType> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();
            builder.HasIndex(x => x.Name)
                .IsUnique();

            builder.Property(x => x.InviteCodeMaxUses)
                .IsRequired();
        }
    }
}
