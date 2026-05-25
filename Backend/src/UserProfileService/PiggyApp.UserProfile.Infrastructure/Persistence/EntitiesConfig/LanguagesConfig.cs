using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class LanguagesConfig : IEntityTypeConfiguration<Language>
    {
        private static IEnumerable<Language> GetDefaultLanguages() =>
            new List<Language>
            {
                Language.CreateSeed(1, "pl", "Polish", "Polski")
            };

        public void Configure(EntityTypeBuilder<Language> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .HasMaxLength(2)
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.NativeName)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasData(GetDefaultLanguages());
        }
    }
}
