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
                Currency.CreateSeed(1, "PLN", "Polish złoty", "zł", 2),
                Currency.CreateSeed(2, "USD", "US Dollar", "$", 2),
                Currency.CreateSeed(3, "EUR", "Euro", "€", 2),
                Currency.CreateSeed(4, "GBP", "British Pound", "£", 2),
                Currency.CreateSeed(5, "JPY", "Japanese Yen", "¥", 0),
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

            builder.Property(x => x.Precision)
                .IsRequired();

            builder.ToTable("Currencies", table =>
                table.HasCheckConstraint("CK_Currencies_Precision", "[Precision] BETWEEN 0 AND 4"));
        }
    }
}
