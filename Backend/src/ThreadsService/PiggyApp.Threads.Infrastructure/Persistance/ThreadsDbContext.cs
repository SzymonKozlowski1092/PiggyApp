using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Infrastructure.Persistance
{
    internal class ThreadsDbContext(DbContextOptions<ThreadsDbContext> options) : DbContext(options)
    {
        public DbSet<InviteCode> InviteCodes { get; set; }
        public DbSet<Domain.Entities.Thread> Threads { get; set; }
        public DbSet<ThreadMember> ThreadMembers { get; set; }
        public DbSet<ThreadMemberRole> ThreadMemberRoles { get; set; }
        public DbSet<ThreadType> ThreadTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ThreadsDbContext).Assembly);
        }
    }
}
