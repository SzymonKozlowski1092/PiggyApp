using Microsoft.EntityFrameworkCore;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.Identity.Infrastructure.Repository
{
    internal sealed class PersonsRepository(UserProfileDbContext dbContext) : IPersonsRepository
    {
        public async Task<Person?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.Persons.FirstOrDefaultAsync(p => p.UserId == id, ct);
    }
}
