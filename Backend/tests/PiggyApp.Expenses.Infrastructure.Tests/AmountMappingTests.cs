using Microsoft.EntityFrameworkCore;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Expenses.Infrastructure.Persistance;
using Xunit;

namespace PiggyApp.Expenses.Infrastructure.Tests;

public sealed class AmountMappingTests
{
    public static TheoryData<Type, string> AmountProperties => new()
    {
        { typeof(Expense), nameof(Expense.TotalOriginalCurrency) },
        { typeof(Expense), nameof(Expense.TotalThreadCurrency) },
        { typeof(ExpenseItem), nameof(ExpenseItem.UnitCostOriginalCurrency) },
        { typeof(ExpenseItem), nameof(ExpenseItem.LineTotalOriginalCurrency) },
        { typeof(ExpenseItem), nameof(ExpenseItem.LineTotalThreadCurrency) },
        { typeof(ExpensePayer), nameof(ExpensePayer.AmountPaidOriginalCurrency) },
        { typeof(ExpensePayer), nameof(ExpensePayer.AmountPaidThreadCurrency) },
        { typeof(ExpenseItemAllocation), nameof(ExpenseItemAllocation.AmountOwedOriginalCurrency) },
        { typeof(ExpenseItemAllocation), nameof(ExpenseItemAllocation.AmountOwedThreadCurrency) },
        { typeof(Settlement), nameof(Settlement.AmountThreadCurrency) }
    };

    [Theory]
    [MemberData(nameof(AmountProperties))]
    public void AmountProperty_UsesExistingDecimalColumnAndRoundTripsValues(Type entityType, string propertyName)
    {
        using var context = NewContext();
        var property = context.Model.FindEntityType(entityType)!.FindProperty(propertyName)!;
        var converter = property.GetTypeMapping().Converter!;

        Assert.Equal(typeof(Amount), property.ClrType);
        Assert.False(property.IsNullable);
        Assert.Equal("decimal(19,4)", property.GetColumnType());
        Assert.Equal(19, property.GetPrecision());
        Assert.Equal(4, property.GetScale());
        Assert.Equal(typeof(decimal), converter.ProviderClrType);

        foreach (var value in new[] { 0m, 0.0001m, 1.230000m, Amount.MaxValue })
        {
            var amount = Amount.Create(value).Value!;
            var stored = Assert.IsType<decimal>(converter.ConvertToProvider(amount));
            var restored = Assert.IsType<Amount>(converter.ConvertFromProvider(stored));

            Assert.Equal(value, stored);
            Assert.Equal(amount, restored);
        }
    }

    [Fact]
    public void AmountRefactor_DoesNotChangeDatabaseSchema()
    {
        using var context = NewContext();

        Assert.False(context.Database.HasPendingModelChanges());
        Assert.DoesNotContain(context.Model.GetEntityTypes(), entity => entity.ClrType == typeof(Amount));
    }

    [Fact]
    public void ChangeTracking_UsesNumericEqualityForAmountSnapshots()
    {
        using var context = NewContext();
        var settlement = Settlement.Create(Guid.NewGuid(), "PLN", Guid.NewGuid(), Guid.NewGuid(),
            Guid.NewGuid(), 1.23m).Value!;
        context.Attach(settlement);
        var property = context.Entry(settlement).Property(entity => entity.AmountThreadCurrency);

        property.CurrentValue = Amount.Create(1.2300m).Value!;
        context.ChangeTracker.DetectChanges();

        Assert.False(property.IsModified);
        Assert.Equal(EntityState.Unchanged, context.Entry(settlement).State);

        property.CurrentValue = Amount.Create(1.24m).Value!;
        context.ChangeTracker.DetectChanges();

        Assert.True(property.IsModified);
        Assert.Equal(1.23m, property.OriginalValue.Value);
    }

    [Fact]
    public void AmountEqualityPredicate_TranslatesToDecimalColumn()
    {
        using var context = NewContext();
        var amount = Amount.Create(1.23m).Value!;

        var sql = context.Expenses.Where(expense => expense.TotalOriginalCurrency == amount).ToQueryString();

        Assert.Contains("[TotalOriginalCurrency] =", sql);
        Assert.Contains("decimal(19,4)", sql);
    }

    [Fact]
    public void NestedAmountValuePredicate_RequiresAnExplicitQueryStrategy()
    {
        using var context = NewContext();

        // EF converts the complete value object, not member access inside a SQL predicate.
        Assert.Throws<InvalidOperationException>(() => context.Expenses
            .Where(expense => expense.TotalOriginalCurrency.Value > 1m)
            .ToQueryString());
    }

    [Fact]
    public void FxRateMapping_RemainsUnchanged()
    {
        using var context = NewContext();
        var property = context.Model.FindEntityType(typeof(Expense))!
            .FindProperty(nameof(Expense.FxRateOriginalToThread))!;
        var converter = property.GetTypeMapping().Converter!;
        var rate = FxRate.Create(FxRate.MaxValue).Value!;

        Assert.Equal("decimal(18,8)", property.GetColumnType());
        Assert.Equal(typeof(decimal), converter.ProviderClrType);
        Assert.Equal(rate, converter.ConvertFromProvider(converter.ConvertToProvider(rate)));
    }

    private static ExpensesDbContext NewContext() => new(
        new DbContextOptionsBuilder<ExpensesDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ExpensesMappingTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options);
}
