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
                new Language { Name = "Polish", Code = "pl" }
            };

        public void Configure(EntityTypeBuilder<Language> builder)
        {
            builder.HasIndex(l => l.Code).IsUnique();
            builder.Property(l => l.Code).HasMaxLength(2);

            builder.HasIndex(l => l.Name).IsUnique();

            builder.HasData(GetDefaultLanguages());
        }
    }
}
