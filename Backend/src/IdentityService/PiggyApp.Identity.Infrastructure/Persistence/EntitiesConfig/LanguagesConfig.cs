using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class LanguagesConfig : IEntityTypeConfiguration<Language>
    {
        public void Configure(EntityTypeBuilder<Language> builder)
        {
            builder.HasIndex(l => l.Code).IsUnique();
            builder.Property(l => l.Code).HasMaxLength(2);

            builder.HasIndex(l => l.Name).IsUnique();
        }
    }
}
