using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Domain.Entities;

namespace PiggyApp.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class VerificationCodesConfig : IEntityTypeConfiguration<VerificationCode>
    {
        public void Configure(EntityTypeBuilder<VerificationCode> builder)
        {
            builder.HasIndex(vc => new { vc.UserId, vc.TypeId }).IsUnique();
        }
    }
}
