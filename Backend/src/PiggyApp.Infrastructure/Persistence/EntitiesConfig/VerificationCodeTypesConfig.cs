using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Domain.Entities;

namespace PiggyApp.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class VerificationCodeTypesConfig : IEntityTypeConfiguration<VerificationCodeType>
    {
        public void Configure(EntityTypeBuilder<VerificationCodeType> builder)
        {
            builder.HasIndex(vct => vct.Name).IsUnique();
        }
    }
}
