using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class CurrenciesConfig : IEntityTypeConfiguration<Currency>
    {
        public void Configure(EntityTypeBuilder<Currency> builder)
        {
            builder.Property(c => c.Code).HasMaxLength(3);
            builder.HasIndex(c => c.Code).IsUnique();

            builder.HasIndex(c => c.Name).IsUnique();

            builder.Property(c => c.Symbol).HasMaxLength(6);
        }
    }
}
