using Microsoft.EntityFrameworkCore;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Infrastructure.Persistance;

namespace PiggyApp.Expenses.Infrastructure.Repositories
{
    internal sealed class ExpenseRepository(ExpensesDbContext dbContext) : IExpenseRepository
    {
        async Task<Expense?> IExpenseRepository.GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.Expenses
                .Include(expense => expense.Items)
                    .ThenInclude(item => item.SplitMethod)
                .Include(expense => expense.Items)
                    .ThenInclude(item => item.Allocations)
                .Include(expense => expense.Payers)
                .AsSplitQuery()
                .FirstOrDefaultAsync(e => e.Id == id, ct);

        public async Task CreateAsync(Expense expense, CancellationToken ct) =>
            await dbContext.Expenses.AddAsync(expense, ct);
    }
}
