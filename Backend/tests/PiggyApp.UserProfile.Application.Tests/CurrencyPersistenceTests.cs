using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Infrastructure.Persistence;

namespace PiggyApp.UserProfile.Application.Tests;

public sealed class CurrencyPersistenceTests
{
    [Fact]
    public void DatabaseModelRequiresPrecisionAndEnforcesItsSupportedRange()
    {
        using var context = CreateContext();
        var currency = context.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(Currency))!;

        Assert.False(currency.FindProperty(nameof(Currency.Precision))!.IsNullable);
        var constraint = Assert.Single(currency.GetCheckConstraints());
        Assert.Equal("CK_Currencies_Precision", constraint.Name);
        Assert.Equal("[Precision] BETWEEN 0 AND 4", constraint.Sql);
    }

    [Fact]
    public void SeededCatalogContainsExplicitPrecisionForEveryCurrency()
    {
        using var context = CreateContext();
        var currency = context.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(Currency))!;
        var seeds = currency.GetSeedData().ToDictionary(
            entry => (string)entry[nameof(Currency.Code)]!,
            entry => (int)entry[nameof(Currency.Precision)]!);

        Assert.Equal(5, seeds.Count);
        Assert.Equal(0, seeds["JPY"]);
        Assert.All(new[] { "PLN", "USD", "EUR", "GBP" }, code => Assert.Equal(2, seeds[code]));
    }

    private static UserProfileDbContext CreateContext() => new(
        new DbContextOptionsBuilder<UserProfileDbContext>()
            .UseSqlServer("Server=127.0.0.1,1;Database=CurrencyModelTests;User Id=unused;Password=unused;TrustServerCertificate=True")
            .Options);
}
