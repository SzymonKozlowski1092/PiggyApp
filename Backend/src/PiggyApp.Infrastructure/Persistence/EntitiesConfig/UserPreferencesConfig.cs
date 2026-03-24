using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Domain.Entities;

namespace PiggyApp.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class UserPreferencesConfig : IEntityTypeConfiguration<UserPreferences>
    {
        public void Configure(EntityTypeBuilder<UserPreferences> builder)
        {
            builder.HasKey(up => up.UserId);
        }
    }
}
