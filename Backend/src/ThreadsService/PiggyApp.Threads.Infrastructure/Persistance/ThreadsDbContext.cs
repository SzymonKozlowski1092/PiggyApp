using Microsoft.EntityFrameworkCore;
using PiggyApp.Threads.Domain.Entities;
using DomainThread = PiggyApp.Threads.Domain.Entities.Thread;

namespace PiggyApp.Threads.Infrastructure.Persistance
{
    internal class ThreadsDbContext(DbContextOptions<ThreadsDbContext> options) : DbContext(options)
    {
        internal const string Schema = "threads";

        public DbSet<InviteCode> InviteCodes { get; set; }
        public DbSet<DomainThread> Threads { get; set; }
        public DbSet<GroupThread> GroupThreads { get; set; }
        public DbSet<ContactThread> ContactThreads { get; set; }
        public DbSet<ThreadMember> ThreadMembers { get; set; }
        public DbSet<ThreadMemberRole> ThreadMemberRoles { get; set; }
        public DbSet<ThreadType> ThreadTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema(Schema);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ThreadsDbContext).Assembly);
        }
    }
}
