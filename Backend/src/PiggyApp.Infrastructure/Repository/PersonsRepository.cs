using Microsoft.EntityFrameworkCore;
using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;
using PiggyApp.Infrastructure.Persistence;

namespace PiggyApp.Infrastructure.Repository
{
    internal sealed class PersonsRepository(PiggyAppDbContext dbContext) : IPersonsRepository
    {
        public async Task<Person?> GetByIdAsync(Guid id) =>
            await dbContext.Persons.FirstOrDefaultAsync(p => p.UserId == id);

        public async Task SaveChangesAsync() =>
            await dbContext.SaveChangesAsync();
    }
}
