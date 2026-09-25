using Microsoft.EntityFrameworkCore;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Infrastructure.Persistance;

namespace PiggyApp.Expenses.Infrastructure.Repositories
{
    internal sealed class ExpenseRepository(ExpensesDbContext dbContext) : IExpenseRepository
    {
        public async Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct) =>
            await dbContext.Expenses
                .Include(expense => expense.Items)
                    .ThenInclude(item => item.SplitMethod)
                .Include(expense => expense.Items)
                    .ThenInclude(item => item.Allocations)
                .Include(expense => expense.Payers)
                .AsSplitQuery()
                .FirstOrDefaultAsync(e => e.Id == id, ct);

        public async Task<IEnumerable<Expense>> GetThreadExpensesAsync(
            Guid threadId,
            Guid? cursor,
            int count,
            SortDirection sortDirection,
            CancellationToken ct)
        {
            var query = dbContext.Expenses
                .AsNoTracking()
                .Where(expense => expense.ThreadId == threadId && expense.DeletedAt == null);

            if (cursor.HasValue)
            {
                var cursorExpense = await dbContext.Expenses
                    .AsNoTracking()
                    .Where(expense => expense.ThreadId == threadId && expense.Id == cursor.Value)
                    .Select(expense => new { expense.Id, expense.ExpenseDate })
                    .FirstOrDefaultAsync(ct);

                if (cursorExpense is null)
                    return [];

                query = sortDirection == SortDirection.Ascending
                    ? query.Where(expense => expense.ExpenseDate > cursorExpense.ExpenseDate ||
                        (expense.ExpenseDate == cursorExpense.ExpenseDate && expense.Id.CompareTo(cursorExpense.Id) > 0))
                    : query.Where(expense => expense.ExpenseDate < cursorExpense.ExpenseDate ||
                        (expense.ExpenseDate == cursorExpense.ExpenseDate && expense.Id.CompareTo(cursorExpense.Id) < 0));
            }

            var orderedQuery = sortDirection == SortDirection.Ascending
                ? query.OrderBy(expense => expense.ExpenseDate).ThenBy(expense => expense.Id)
                : query.OrderByDescending(expense => expense.ExpenseDate).ThenByDescending(expense => expense.Id);

            return await orderedQuery.Take(count).ToListAsync(ct);
        }

        public async Task CreateAsync(Expense expense, CancellationToken ct) =>
            await dbContext.Expenses.AddAsync(expense, ct);
    }
}
