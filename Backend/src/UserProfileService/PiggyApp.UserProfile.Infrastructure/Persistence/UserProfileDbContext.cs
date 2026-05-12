using Microsoft.EntityFrameworkCore;
using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Infrastructure.Persistence
{
    public class UserProfileDbContext(DbContextOptions<UserProfileDbContext> options) : DbContext(options)
    {
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<UserPreferences> UserPreferences { get; set; }
        public DbSet<Profile> Profiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserProfileDbContext).Assembly);
        }
    }
}
