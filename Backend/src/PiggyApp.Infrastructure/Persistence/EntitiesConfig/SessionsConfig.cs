using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Domain.Entities;

namespace PiggyApp.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class SessionsConfig : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.HasIndex(s => s.RefreshTokenHash).IsUnique();
        }
    }
}
