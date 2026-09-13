using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Domain.Tests;

public sealed class ExpenseAllocationTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid[] Members =
    [
        Guid.Parse("00000000-0000-0000-0000-000000000001"),
        Guid.Parse("00000000-0000-0000-0000-000000000002"),
        Guid.Parse("00000000-0000-0000-0000-000000000003")
    ];

    public static TheoryData<string, string, int, int, decimal[], decimal[]> EqualSplitCases => new()
    {
        { "PLN", "PLN", 2, 2, [3.34m, 3.33m, 3.33m], [3.34m, 3.33m, 3.33m] },
        { "JPY", "JPY", 0, 0, [4m, 3m, 3m], [4m, 3m, 3m] },
        { "JPY", "PLN", 0, 2, [4m, 3m, 3m], [3.34m, 3.33m, 3.33m] },
        { "PLN", "JPY", 2, 0, [3.34m, 3.33m, 3.33m], [4m, 3m, 3m] },
        { "KWD", "PLN", 3, 2, [3.334m, 3.333m, 3.333m], [3.34m, 3.33m, 3.33m] }
    };

    [Theory]
    [MemberData(nameof(EqualSplitCases))]
    public void AddItem_splits_using_each_expense_currency_and_preserves_both_totals(
        string originalCurrency,
        string threadCurrency,
        int originalPrecision,
        int threadPrecision,
        decimal[] expectedOriginalAmounts,
        decimal[] expectedThreadAmounts)
    {
        var expense = CreateExpense(originalCurrency, threadCurrency, originalPrecision, threadPrecision);
        var split = new EqualSplit([Members[2], Members[0], Members[1]]);

        var result = expense.AddItem("Dinner", 10m, 1m, split);

        Assert.True(result.IsSuccess, result.Error?.Message);
        var item = Assert.Single(expense.Items);
        var allocations = item.Allocations.OrderBy(allocation => allocation.ThreadMemberId).ToArray();
        Assert.Equal(Members, allocations.Select(allocation => allocation.ThreadMemberId));
        Assert.Equal(expectedOriginalAmounts, allocations.Select(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal(expectedThreadAmounts, allocations.Select(allocation => allocation.AmountOwedThreadCurrency));
        Assert.Equal(10m, item.LineTotalOriginalCurrency);
        Assert.Equal(10m, item.LineTotalThreadCurrency);
        Assert.Equal(item.LineTotalOriginalCurrency, allocations.Sum(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal(item.LineTotalThreadCurrency, allocations.Sum(allocation => allocation.AmountOwedThreadCurrency));
    }

    public static TheoryData<decimal, decimal> ConvertedMidpoints => new()
    {
        { 1.005m, 1.00m },
        { 1.015m, 1.02m },
        { 1.025m, 1.02m }
    };

    [Theory]
    [MemberData(nameof(ConvertedMidpoints))]
    public void AddItem_rounds_converted_total_to_thread_currency_using_ToEven(
        decimal exchangeRate,
        decimal expectedThreadTotal)
    {
        var expense = CreateExpense("JPY", "PLN", 0, 2, exchangeRate);

        var result = expense.AddItem("Ticket", 1m, 1m, new EqualSplit([Members[0]]));

        Assert.True(result.IsSuccess, result.Error?.Message);
        var item = Assert.Single(expense.Items);
        var allocation = Assert.Single(item.Allocations);
        Assert.Equal(1m, item.LineTotalOriginalCurrency);
        Assert.Equal(expectedThreadTotal, item.LineTotalThreadCurrency);
        Assert.Equal(item.LineTotalOriginalCurrency, allocation.AmountOwedOriginalCurrency);
        Assert.Equal(item.LineTotalThreadCurrency, allocation.AmountOwedThreadCurrency);
    }

    [Theory]
    [InlineData("JPY", "PLN", 0, 2)]
    [InlineData("PLN", "JPY", 2, 0)]
    public void AddItem_rejects_insufficient_minor_units_in_either_currency_without_mutating_expense(
        string originalCurrency,
        string threadCurrency,
        int originalPrecision,
        int threadPrecision)
    {
        var expense = CreateExpense(originalCurrency, threadCurrency, originalPrecision, threadPrecision);
        var existingResult = expense.AddItem("Existing item", 10m, 1m, new EqualSplit(Members), addedAt: CreatedAt);
        Assert.True(existingResult.IsSuccess, existingResult.Error?.Message);
        var existingItem = Assert.Single(expense.Items);

        var result = expense.AddItem("Too small", 2m, 1m, new EqualSplit(Members), addedAt: CreatedAt.AddHours(1));

        Assert.True(result.IsFailure);
        Assert.Equal("Allocation.EqualSplitAmountsTooSmall", result.Error!.Code);
        Assert.Same(existingItem, Assert.Single(expense.Items));
        Assert.Equal(CreatedAt, expense.UpdatedAt);
    }

    [Fact]
    public void Existing_expense_keeps_saved_precision_when_currency_definition_changes()
    {
        var originalCurrency = CurrencySnapshot.Create("JPY", 0).Value!;
        var threadCurrency = CurrencySnapshot.Create("PLN", 2).Value!;
        var expense = CreateExpense(originalCurrency, threadCurrency);

        originalCurrency = CurrencySnapshot.Create("JPY", 2).Value!;
        threadCurrency = CurrencySnapshot.Create("PLN", 3).Value!;
        var newExpense = CreateExpense(originalCurrency, threadCurrency);

        var result = expense.AddItem("Dinner", 10m, 1m, new EqualSplit(Members));
        var newResult = newExpense.AddItem("Dinner", 10m, 1m, new EqualSplit(Members));

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(newResult.IsSuccess, newResult.Error?.Message);
        Assert.Equal("JPY", expense.OriginalCurrencyCode.Value);
        Assert.Equal("PLN", expense.ThreadCurrencyCode.Value);
        Assert.Equal(0, expense.OriginalCurrencyPrecision);
        Assert.Equal(2, expense.ThreadCurrencyPrecision);
        var allocations = Assert.Single(expense.Items).Allocations.OrderBy(allocation => allocation.ThreadMemberId).ToArray();
        Assert.Equal([4m, 3m, 3m], allocations.Select(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal([3.34m, 3.33m, 3.33m], allocations.Select(allocation => allocation.AmountOwedThreadCurrency));
        var newAllocations = Assert.Single(newExpense.Items).Allocations.OrderBy(allocation => allocation.ThreadMemberId).ToArray();
        Assert.Equal([3.34m, 3.33m, 3.33m], newAllocations.Select(allocation => allocation.AmountOwedOriginalCurrency));
        Assert.Equal([3.334m, 3.333m, 3.333m], newAllocations.Select(allocation => allocation.AmountOwedThreadCurrency));
    }

    [Theory]
    [InlineData(2, 0)]
    [InlineData(0, 2)]
    public void Create_rejects_inconsistent_precision_for_the_same_normalized_currency(
        int originalPrecision, int threadPrecision)
    {
        var result = Expense.Create(
            "Weekend trip",
            CurrencySnapshot.Create(" pln ", originalPrecision).Value!,
            CurrencySnapshot.Create("PLN", threadPrecision).Value!,
            1m,
            CreatedAt,
            Members[0],
            Guid.Parse("00000000-0000-0000-0000-000000000010"),
            CreatedAt);

        Assert.True(result.IsFailure);
        Assert.Equal("Expense.InconsistentCurrencyPrecision", result.Error!.Code);
        Assert.Null(result.Value);
    }

    [Theory]
    [InlineData(true, "Expense.OriginalCurrencyRequired")]
    [InlineData(false, "Expense.ThreadCurrencyRequired")]
    public void Create_rejects_missing_currency_snapshot(bool originalMissing, string expectedError)
    {
        var snapshot = CurrencySnapshot.Create("PLN", 2).Value!;
        var result = Expense.Create(
            "Weekend trip",
            originalMissing ? null! : snapshot,
            originalMissing ? snapshot : null!,
            1m,
            CreatedAt,
            Members[0],
            Guid.Parse("00000000-0000-0000-0000-000000000010"),
            CreatedAt);

        Assert.True(result.IsFailure);
        Assert.Equal(expectedError, result.Error!.Code);
    }

    private static Expense CreateExpense(
        string originalCurrency,
        string threadCurrency,
        int originalPrecision,
        int threadPrecision,
        decimal exchangeRate = 1m)
    {
        var originalSnapshot = CurrencySnapshot.Create(originalCurrency, originalPrecision);
        var threadSnapshot = CurrencySnapshot.Create(threadCurrency, threadPrecision);
        Assert.True(originalSnapshot.IsSuccess, originalSnapshot.Error?.Message);
        Assert.True(threadSnapshot.IsSuccess, threadSnapshot.Error?.Message);
        return CreateExpense(originalSnapshot.Value!, threadSnapshot.Value!, exchangeRate);
    }

    private static Expense CreateExpense(
        CurrencySnapshot originalCurrency,
        CurrencySnapshot threadCurrency,
        decimal exchangeRate = 1m)
    {
        var result = Expense.Create(
            "Weekend trip",
            originalCurrency,
            threadCurrency,
            exchangeRate,
            CreatedAt,
            Members[0],
            Guid.Parse("00000000-0000-0000-0000-000000000010"),
            CreatedAt);

        Assert.True(result.IsSuccess, result.Error?.Message);
        return result.Value!;
    }
}
