using Microsoft.EntityFrameworkCore;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Identity.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Repository
{
    internal sealed class UsersRepository(IdentityDbContext dbContext) : IUsersRepository
    {
        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

        public Task<User?> GetSnapshotByIdAsync(Guid id, CancellationToken ct) =>
            dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
            await dbContext.Users.FirstOrDefaultAsync(u => email == u.Email, ct);

        public Task<Guid?> GetIdByEmailAsync(string email, CancellationToken ct) =>
            dbContext.Users.Where(u => u.Email == email).Select(u => (Guid?)u.Id).FirstOrDefaultAsync(ct);

        public async Task<Guid> CreateAsync(User user, CancellationToken ct)
        {
            await dbContext.Users.AddAsync(user, ct);
            return user.Id;
        }

        public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct) =>
            await dbContext.Users.AnyAsync(u => email == u.Email, ct);
    }
}
