using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class VerificationCodeTypesConfig : IEntityTypeConfiguration<VerificationCodeType>
    {
        public void Configure(EntityTypeBuilder<VerificationCodeType> builder)
        {
            builder.HasIndex(vct => vct.Name).IsUnique();
        }
    }
}
