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
                new Currency { Name = "Polish złoty", Code = "PLN", Symbol = "zł" },
                new Currency { Name = "US Dollar", Code = "USD", Symbol = "$" },
                new Currency { Name = "Euro", Code = "EUR", Symbol = "€" },
                new Currency { Name = "British Pound", Code = "GBP", Symbol = "£" },
                new Currency { Name = "Japanese Yen", Code = "JPY", Symbol = "¥" },
            };

        public void Configure(EntityTypeBuilder<Currency> builder)
        {
            builder.Property(c => c.Code).HasMaxLength(3);
            builder.HasIndex(c => c.Code).IsUnique();

            builder.HasIndex(c => c.Name).IsUnique();

            builder.Property(c => c.Symbol).HasMaxLength(6);

            builder.HasData(GetDefaultCurrencies());
        }
    }
}
