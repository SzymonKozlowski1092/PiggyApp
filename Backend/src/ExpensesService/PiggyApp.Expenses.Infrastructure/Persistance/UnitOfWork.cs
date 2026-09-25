using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PiggyApp.Expenses.Application.Abstractions;

namespace PiggyApp.Expenses.Infrastructure.Persistance
{
    internal sealed class UnitOfWork(
        ExpensesDbContext dbContext) : IUnitOfWork
    {
        public async Task SaveChangesAsync(CancellationToken ct = default) =>
            await dbContext.SaveChangesAsync(ct);
    }
}
