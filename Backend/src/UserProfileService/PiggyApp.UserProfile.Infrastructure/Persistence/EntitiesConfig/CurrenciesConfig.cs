using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class CurrenciesConfig : IEntityTypeConfiguration<Currency>
    {
        private static IEnumerable<Currency> GetDefaultCurrencies() =>
            new List<Currency>
            {
                Currency.CreateSeed(1, "PLN", "Polish złoty", "zł"),
                Currency.CreateSeed(2, "USD", "US Dollar", "$"),
                Currency.CreateSeed(3, "EUR", "Euro", "€"),
                Currency.CreateSeed(4, "GBP", "British Pound", "£"),
                Currency.CreateSeed(5, "JPY", "Japanese Yen", "¥"),
            };

        public void Configure(EntityTypeBuilder<Currency> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .HasMaxLength(3)
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Symbol)
                .HasMaxLength(10)
                .IsRequired(false);

            builder.HasData(GetDefaultCurrencies());
        }
    }
}
