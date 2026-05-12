using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.ValueObjects;

namespace PiggyApp.UserProfile.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class ProfilesConfig : IEntityTypeConfiguration<Profile>
    {
        public void Configure(EntityTypeBuilder<Profile> builder)
        {
            builder.HasKey(up => up.UserId);

            builder.Property(p => p.UserId)
                .ValueGeneratedNever();

            builder.ComplexProperty(p => p.Username, username =>
            {
                username.Property(x => x.Value)
                    .HasColumnName("Username")
                    .HasMaxLength(50)
                    .IsRequired();
            });

            builder.Property(p => p.AvatarUrl)
             .HasConversion(
                 avatarUrl => avatarUrl == null ? null : avatarUrl.Value,
                 value => string.IsNullOrWhiteSpace(value)
                     ? null
                     : AvatarUrl.Create(value).Value!)
             .HasColumnName("AvatarUrl")
             .HasMaxLength(3000)
             .IsRequired(false);
        }
    }
}
