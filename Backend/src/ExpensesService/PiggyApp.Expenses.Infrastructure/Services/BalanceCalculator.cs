using Microsoft.EntityFrameworkCore;
using PiggyApp.Expenses.Domain.Models;
using PiggyApp.Expenses.Domain.Services;
using PiggyApp.Expenses.Infrastructure.Persistance;

namespace PiggyApp.Expenses.Infrastructure.Services
{
    internal sealed class BalanceCalculator(ExpensesDbContext dbContext) : IBalanceCalculator
    {
        public async Task<IReadOnlyList<ThreadMemberBalance>> GetThreadBalancesAsync(
            Guid threadId, CancellationToken ct = default)
        {
            var paid = await (
                from payer in dbContext.ExpensePayers.AsNoTracking()
                join expense in dbContext.Expenses.AsNoTracking()
                    on payer.ExpenseId equals expense.Id
                where expense.ThreadId == threadId
                      && expense.DeletedAt == null
                select new
                {
                    payer.ThreadMemberId,
                    Amount = payer.AmountPaidThreadCurrency
                })
                .ToListAsync(ct);

            var owed = await (
                from allocation in dbContext.ExpenseItemAllocations.AsNoTracking()
                join item in dbContext.ExpenseItems.AsNoTracking()
                    on allocation.ExpenseItemId equals item.Id
                join expense in dbContext.Expenses.AsNoTracking()
                    on item.ExpenseId equals expense.Id
                where expense.ThreadId == threadId
                      && expense.DeletedAt == null
                select new
                {
                    allocation.ThreadMemberId,
                    Amount = allocation.AmountOwedThreadCurrency
                })
                .ToListAsync(ct);

            var settlements = await dbContext.Settlements
                .AsNoTracking()
                .Where(x =>
                    x.ThreadId == threadId &&
                    x.DeletedAt == null)
                .Select(x => new
                {
                    x.FromThreadMemberId,
                    x.ToThreadMemberId,
                    Amount = x.AmountThreadCurrency
                })
                .ToListAsync(ct);

            var movements = new List<BalanceMovement>(
                paid.Count +
                owed.Count +
                settlements.Count * 2);

            movements.AddRange(
                paid.Select(x =>
                    new BalanceMovement(
                        x.ThreadMemberId,
                        x.Amount.Value)));

            movements.AddRange(
                owed.Select(x =>
                    new BalanceMovement(
                        x.ThreadMemberId,
                        -x.Amount.Value)));

            foreach (var settlement in settlements)
            {
                movements.Add(new BalanceMovement(
                    settlement.FromThreadMemberId,
                    settlement.Amount.Value));

                movements.Add(new BalanceMovement(
                    settlement.ToThreadMemberId,
                    -settlement.Amount.Value));
            }

            return movements
                .GroupBy(x => x.ThreadMemberId)
                .Select(group => new ThreadMemberBalance(
                    group.Key,
                    group.Sum(x => x.Amount)))
                .ToList();
        }

        private sealed record BalanceMovement(
            Guid ThreadMemberId,
            decimal Amount);
    }
}
