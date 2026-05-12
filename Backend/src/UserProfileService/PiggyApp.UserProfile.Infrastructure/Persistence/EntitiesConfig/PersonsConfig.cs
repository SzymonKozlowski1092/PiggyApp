using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class PersonsConfig : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.HasKey(p => p.UserId);

            builder.Property(p => p.UserId).ValueGeneratedNever();

            builder.ComplexProperty(p => p.FullName, fullName =>
            {
                fullName.Property(fn => fn.FirstName).HasMaxLength(100).HasColumnName("FirstName").IsRequired();
                fullName.Property(fn => fn.LastName).HasMaxLength(100).HasColumnName("LastName").IsRequired();
            });

            builder.ComplexProperty(p => p.DateOfBirth, dob =>
            {
                dob.Property(x => x.Value)
                    .HasColumnName("DateOfBirth")
                    .HasColumnType("date")
                    .IsRequired();
            });
        }
    }
}
