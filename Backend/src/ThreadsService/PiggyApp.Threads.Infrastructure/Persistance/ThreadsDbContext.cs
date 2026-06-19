using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Infrastructure.Persistance
{
    internal class ThreadsDbContext(DbContextOptions<ThreadsDbContext> options) : DbContext(options)
    {
        public DbSet<InviteCode> InviteCodes { get; set; }
        public DbSet<Domain.Entities.Thread> Threads { get; set; }
        public DbSet<GroupThread> GroupThreads { get; set; }
        public DbSet<ContactThread> ContactThreads { get; set; }
        public DbSet<GroupThreadMember> GroupThreadMembers { get; set; }
        public DbSet<GroupThreadMemberRole> GroupThreadMemberRoles { get; set; }
        public DbSet<ThreadType> ThreadTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ThreadsDbContext).Assembly);
        }
    }
}
