using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Domain.Entities;

namespace PiggyApp.Infrastructure.Persistence.EntitiesConfig
{
    internal class VerificationCodesConfig : IEntityTypeConfiguration<VerificationCode>
    {
        public void Configure(EntityTypeBuilder<VerificationCode> builder)
        {
            builder.Property(vc => vc.Code).HasMaxLength(6);

            builder.HasIndex(vc => new { vc.UserId, vc.TypeId }).IsUnique();
        }
    }
}
