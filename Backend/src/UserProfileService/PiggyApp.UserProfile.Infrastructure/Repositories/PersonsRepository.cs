using Microsoft.EntityFrameworkCore;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.UserProfile.Infrastructure.Repositories
{
    internal sealed class PersonsRepository(UserProfileDbContext dbContext) : IPersonsRepository
    {
        public Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct = default) =>
            dbContext.Persons.AnyAsync(p => p.UserId == id, ct);

        public async Task<Person?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.Persons.FirstOrDefaultAsync(p => p.UserId == id, ct);

        public async Task CreateAsync(Person person, CancellationToken ct = default) =>
            await dbContext.Persons.AddAsync(person, ct);
    }
}
