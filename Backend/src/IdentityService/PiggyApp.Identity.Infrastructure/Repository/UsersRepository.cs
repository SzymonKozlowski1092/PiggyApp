using Microsoft.EntityFrameworkCore;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Identity.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Repository
{
    internal sealed class UsersRepository(PiggyAppDbContext dbContext) : IUsersRepository
    {
        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
            await dbContext.Users.FirstOrDefaultAsync(u => email == u.Email, ct);

        public async Task<Guid> CreateAsync(User user, CancellationToken ct)
        {
            await dbContext.Users.AddAsync(user, ct);
            return user.Id;
        }

        public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct) =>
            await dbContext.Users.AnyAsync(u => email == u.Email, ct);
    }
}
