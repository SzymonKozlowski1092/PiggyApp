using System.Globalization;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Models.ExpenseItems;
using PiggyApp.Expenses.Domain.Models.Payers;
using PiggyApp.Expenses.Domain.ValueObjects;
using Xunit;

namespace PiggyApp.Expenses.Domain.Tests;

public sealed class ExpenseAmountTests
{
    private static readonly Guid MemberA = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid MemberB = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly DateTimeOffset CreatedAt = new(2020, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(0, "0.4", "0.6")]
    [InlineData(2, "0.3333", "0.6667")]
    [InlineData(4, "0.00001", "0.99999")]
    public void Update_RejectsPayersExceedingExpenseCurrencyPrecision(
        int precision, string firstAmount, string secondAmount)
    {
        var expense = NewExpense(precision);

        var result = expense.Update(
            items: [Item(1m)],
            payers: [new(MemberA, Parse(firstAmount)), new(MemberB, Parse(secondAmount))]);

        Assert.Equal("ExpensePayer.AmountPaidTooManyFractionalDigits", result.Error?.Code);
        Assert.Empty(expense.Items);
        Assert.Empty(expense.Payers);
        Assert.Equal(Amount.Zero, expense.TotalOriginalCurrency);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    [InlineData(29)]
    public void PayerValidation_RejectsUnsupportedPrecisionWithoutThrowing(int precision)
    {
        var result = new CreatePayer(MemberA, 1m).Validate(precision);

        Assert.True(result.IsFailure);
    }

    [Theory]
    [InlineData(0, "1.0000")]
    [InlineData(2, "1.2300")]
    [InlineData(4, "1.23450000")]
    public void Update_AcceptsTrailingZerosAndAllowsSubsequentRename(int precision, string price)
    {
        var expense = NewExpense(precision);
        var amount = Parse(price);

        var result = expense.Update(items: [Item(amount)], payers: [new(MemberA, amount)]);
        var renameResult = expense.Update(name: "Renamed");

        Assert.True(result.IsSuccess);
        Assert.True(renameResult.IsSuccess);
        Assert.Equal("Renamed", expense.Name.Value);
        var payer = Assert.Single(expense.Payers);
        Assert.Equal(payer.AmountPaidOriginalCurrency, payer.AmountPaidThreadCurrency);
    }

    [Fact]
    public void Update_RejectsUnitCostThatWouldBeRoundedToZeroInStorage()
    {
        var expense = NewExpense();

        var result = expense.Update(items: [Item(0.00001m, 1000m)], payers: [new(MemberA, 0.01m)]);

        Assert.Equal("ExpenseItem.InvalidUnitCostOriginalCurrency", result.Error?.Code);
    }

    [Fact]
    public void Update_RejectsUnitCostOutsideStorageRangeEvenWhenLineTotalFits()
    {
        var expense = NewExpense();

        var result = expense.Update(
            items: [Item(1_000_000_000_000_000m, 0.0001m)],
            payers: [new(MemberA, 100_000_000_000m)]);

        Assert.Equal("ExpenseItem.InvalidUnitCostOriginalCurrency", result.Error?.Code);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Update_RejectsLineTotalsOutsideStorageRange(bool converted)
    {
        var expense = NewExpense(fxRate: converted ? 3m : 1m);

        var result = converted
            ? expense.Update(items: [Item(500_000_000_000_000m)],
                payers: [new(MemberA, 500_000_000_000_000m)])
            : expense.Update(items: [Item(500_000_000_000_000m, 2m)],
                payers: [new(MemberA, 500_000_000_000_000m), new(MemberB, 500_000_000_000_000m)]);

        Assert.Equal("Allocation.AmountsOutOfRange", result.Error?.Code);
        Assert.Empty(expense.Items);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Update_RejectsAggregateOverflowWithoutChangingExistingState(bool converted)
    {
        var expense = NewExpense(fxRate: converted ? 2m : 1m);
        Assert.True(expense.Update(items: [Item(10m)], payers: [new(MemberA, 10m)],
            editedAt: CreatedAt.AddMinutes(1)).IsSuccess);
        var existingItem = Assert.Single(expense.Items);
        var existingPayer = Assert.Single(expense.Payers);
        var previousUpdatedAt = expense.UpdatedAt;
        var amount = converted ? 300_000_000_000_000m : 600_000_000_000_000m;

        var result = expense.Update(name: "Should not be applied",
            items: [Item(amount), Item(amount)],
            payers: [new(MemberA, amount), new(MemberB, amount)],
            editedAt: CreatedAt.AddMinutes(2));

        Assert.Equal("Expense.AmountsOutOfRange", result.Error?.Code);
        Assert.Equal("Expense", expense.Name.Value);
        Assert.Same(existingItem, Assert.Single(expense.Items));
        Assert.Same(existingPayer, Assert.Single(expense.Payers));
        Assert.Equal(10m, existingPayer.AmountPaidOriginalCurrency.Value);
        Assert.Equal(10m, expense.TotalOriginalCurrency.Value);
        Assert.Equal(converted ? 20m : 10m, expense.TotalThreadCurrency.Value);
        Assert.Equal(previousUpdatedAt, expense.UpdatedAt);
    }

    [Fact]
    public void Update_AcceptsMaximumStorableAmountWithFourDigitCurrency()
    {
        const decimal amount = 999_999_999_999_999.9999m;
        var expense = NewExpense(precision: 4);

        var result = expense.Update(items: [Item(amount)], payers: [new(MemberA, amount)]);

        Assert.True(result.IsSuccess);
        Assert.Equal(amount, expense.TotalOriginalCurrency.Value);
        Assert.Equal(amount, expense.TotalThreadCurrency.Value);
        Assert.Equal(amount, Assert.Single(Assert.Single(expense.Items).Allocations).AmountOwedThreadCurrency.Value);
    }

    [Fact]
    public void Update_AcceptsConvertedPayerAmountRoundedToZeroAndKeepsTotalsBalanced()
    {
        var expense = NewExpense(fxRate: 0.01m);

        var result = expense.Update(items: [Item(1m)],
            payers: [new(MemberA, 0.01m), new(MemberB, 0.99m)]);

        Assert.True(result.IsSuccess);
        Assert.Equal(Amount.Zero, expense.Payers.Single(p => p.ThreadMemberId == MemberA).AmountPaidThreadCurrency);
        Assert.Equal(expense.TotalThreadCurrency.Value, expense.Payers.Sum(p => p.AmountPaidThreadCurrency.Value));
    }

    [Fact]
    public void Update_ManagesItemsAndPayersAndDeleteBlocksFurtherUpdates()
    {
        var expense = NewExpense();
        Assert.True(expense.Update(items: [Item(10m)], payers: [new(MemberA, 10m)]).IsSuccess);
        var existingPayer = Assert.Single(expense.Payers);

        Assert.True(expense.Update(items: [Item(15m), Item(5m)],
            payers: [new(MemberA, 8m), new(MemberB, 12m)]).IsSuccess);
        Assert.Same(existingPayer, expense.Payers.Single(p => p.ThreadMemberId == MemberA));
        Assert.Equal(20m, expense.TotalOriginalCurrency.Value);
        Assert.True(expense.Update(items: [Item(5m)], payers: [new(MemberB, 5m)]).IsSuccess);
        Assert.Equal(MemberB, Assert.Single(expense.Payers).ThreadMemberId);
        Assert.True(expense.Update(items: [], payers: []).IsSuccess);
        Assert.Equal(Amount.Zero, expense.TotalThreadCurrency);
        Assert.Empty(expense.Items);
        Assert.Empty(expense.Payers);
        Assert.True(expense.Delete().IsSuccess);
        Assert.Equal("Expense.Deleted", expense.Update(name: "Blocked").Error?.Code);
    }

    [Fact]
    public void Update_UsesSeparateOriginalAndThreadCurrencyPrecisions()
    {
        var expense = NewExpense(precision: 2, fxRate: 100m, threadPrecision: 0);

        var result = expense.Update(
            items: [new("Item", 0.03m, 1m, new EqualSplit([MemberA, MemberB]))],
            payers: [new(MemberA, 0.01m), new(MemberB, 0.02m)]);

        Assert.True(result.IsSuccess);
        Assert.Equal(0.03m, expense.TotalOriginalCurrency.Value);
        Assert.Equal(3m, expense.TotalThreadCurrency.Value);
        Assert.All(expense.Payers, payer =>
            Assert.Equal(decimal.Truncate(payer.AmountPaidThreadCurrency.Value), payer.AmountPaidThreadCurrency.Value));
        var allocations = Assert.Single(expense.Items).Allocations;
        Assert.Equal(0.03m, allocations.Sum(a => a.AmountOwedOriginalCurrency.Value));
        Assert.Equal(3m, allocations.Sum(a => a.AmountOwedThreadCurrency.Value));
    }

    private static Expense NewExpense(int precision = 2, decimal fxRate = 1m, int? threadPrecision = null)
    {
        var original = CurrencySnapshot.Create("PLN", precision).Value!;
        var thread = CurrencySnapshot.Create(fxRate == 1m ? "PLN" : "EUR", threadPrecision ?? precision).Value!;
        return Expense.Create("Expense", original, thread, fxRate, CreatedAt,
            MemberA, Guid.NewGuid(), CreatedAt).Value!;
    }

    private static CreateExpenseItem Item(decimal price, decimal quantity = 1m) =>
        new("Item", price, quantity, new EqualSplit([MemberA]));

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
