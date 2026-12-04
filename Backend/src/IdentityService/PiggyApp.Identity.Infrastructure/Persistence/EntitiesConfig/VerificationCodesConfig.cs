using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class VerificationCodesConfig : IEntityTypeConfiguration<VerificationCode>
    {
        public void Configure(EntityTypeBuilder<VerificationCode> builder)
        {
            builder.Property(code => code.TargetEmail).HasMaxLength(254);
        }
    }
}
