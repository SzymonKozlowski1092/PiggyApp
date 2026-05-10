using Microsoft.EntityFrameworkCore;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Identity.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Repository
{
    internal sealed class PersonsRepository(PiggyAppDbContext dbContext) : IPersonsRepository
    {
        public async Task<Person?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.Persons.FirstOrDefaultAsync(p => p.UserId == id, ct);
    }
}
