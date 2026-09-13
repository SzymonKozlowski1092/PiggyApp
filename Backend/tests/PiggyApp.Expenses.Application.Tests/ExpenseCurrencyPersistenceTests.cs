using Microsoft.EntityFrameworkCore;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Expenses.Infrastructure.Persistance;

namespace PiggyApp.Expenses.Application.Tests;

public sealed class ExpenseCurrencyPersistenceTests
{
    [Fact]
    public async Task Reloaded_expense_allocates_using_persisted_currency_precision_without_catalog_access()
    {
        var createdAt = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        Guid[] members =
        [
            Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Guid.Parse("00000000-0000-0000-0000-000000000002"),
            Guid.Parse("00000000-0000-0000-0000-000000000003")
        ];
        var createResult = Expense.Create(
            "Weekend trip",
            CurrencySnapshot.Create("ABC", 3).Value!,
            CurrencySnapshot.Create("JPY", 0).Value!,
            1m, createdAt, members[0], Guid.NewGuid(), createdAt);
        Assert.True(createResult.IsSuccess, createResult.Error?.Message);
        var expense = createResult.Value!;
        var initialAdd = expense.AddItem("Existing dinner", 10m, 1m, new EqualSplit(members), addedAt: createdAt);
        Assert.True(initialAdd.IsSuccess, initialAdd.Error?.Message);
        var persistedItemId = Assert.Single(expense.Items).Id;
        var options = new DbContextOptionsBuilder<ExpensesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using (var writeContext = new ExpensesDbContext(options))
        {
            writeContext.Expenses.Add(expense);
            await writeContext.SaveChangesAsync();
        }

        await using var readContext = new ExpensesDbContext(options);
        var reloaded = await readContext.Expenses
            .Include(saved => saved.Items)
            .ThenInclude(item => item.Allocations)
            .SingleAsync(saved => saved.Id == expense.Id);

        Assert.NotSame(expense, reloaded);
        Assert.Equal("ABC", reloaded.OriginalCurrencyCode.Value);
        Assert.Equal(3, reloaded.OriginalCurrencyPrecision);
        Assert.Equal("JPY", reloaded.ThreadCurrencyCode.Value);
        Assert.Equal(0, reloaded.ThreadCurrencyPrecision);
        Assert.Equal(persistedItemId, Assert.Single(reloaded.Items).Id);

        var addResult = reloaded.AddItem("New dinner", 10m, 1m, new EqualSplit(members), position: 1);

        Assert.True(addResult.IsSuccess, addResult.Error?.Message);
        Assert.Equal(2, reloaded.Items.Count);
        var newItem = Assert.Single(reloaded.Items, item => item.Id != persistedItemId);
        var allocations = newItem.Allocations.OrderBy(allocation => allocation.ThreadMemberId).ToArray();
        Assert.Equal(new[] { 3.334m, 3.333m, 3.333m }, allocations.Select(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal(new[] { 4m, 3m, 3m }, allocations.Select(allocation => allocation.AmountOwedThreadCurrency));
        Assert.Equal(newItem.LineTotalOriginalCurrency, allocations.Sum(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal(newItem.LineTotalThreadCurrency, allocations.Sum(allocation => allocation.AmountOwedThreadCurrency));
    }
}
