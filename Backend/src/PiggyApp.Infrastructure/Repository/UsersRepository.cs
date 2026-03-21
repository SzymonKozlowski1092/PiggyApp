using Microsoft.EntityFrameworkCore;
using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;
using PiggyApp.Infrastructure.Persistence;

namespace PiggyApp.Infrastructure.Repository
{
    internal sealed class UsersRepository(PiggyAppDbContext dbContext) : IUsersRepository
    {
        public async Task<User?> GetByIdAsync(Guid id) =>
            await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);

        public async Task<User?> GetByEmailAsync(string email) =>
            await dbContext.Users.FirstOrDefaultAsync(u => email == u.Email);

        public async Task<Guid> CreateAsync(User user)
        {
            await dbContext.Users.AddAsync(user);
            return user.Id;
        }

        public async Task<bool> ExistsByEmailAsync(string email) =>
            await dbContext.Users.AnyAsync(u => email == u.Email);

        public async Task SaveChangesAsync() =>
            await dbContext.SaveChangesAsync();

        
    }
}
