using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class VerificationCodeTypesConfig : IEntityTypeConfiguration<VerificationCodeType>
    {
        private static IEnumerable<VerificationCodeType> GetDefaultVerificationCodeTypes() =>
            new List<VerificationCodeType>
            {
                new VerificationCodeType { Id = 1, Name = "EmailConfirmation", MaxAttempts = 3 },
                new VerificationCodeType { Id = VerificationCodeTypeIds.PasswordReset, Name = "PasswordReset", MaxAttempts = 3 },
                new VerificationCodeType { Id = VerificationCodeTypeIds.EmailChange, Name = "EmailChange", MaxAttempts = 3 },
            };

        public void Configure(EntityTypeBuilder<VerificationCodeType> builder)
        {
            builder.HasIndex(vct => vct.Name).IsUnique();

            builder.HasData(GetDefaultVerificationCodeTypes());
        }
    }
}
