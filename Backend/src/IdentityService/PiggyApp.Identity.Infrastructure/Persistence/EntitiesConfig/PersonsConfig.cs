using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Infrastructure.Persistence.EntitiesConfig
{
    internal sealed class PersonsConfig : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.HasKey(p => p.UserId);
        }
    }
}
