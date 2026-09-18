using System.Globalization;
using PiggyApp.Expenses.Domain.ValueObjects;
using Xunit;

namespace PiggyApp.Expenses.Domain.Tests;

public sealed class FxRateTests
{
    [Theory]
    [InlineData("-1")]
    [InlineData("0")]
    [InlineData("0.000000001")]
    [InlineData("1.000000001")]
    [InlineData("10000000000")]
    public void Create_RejectsRatesOutsideStorageRangeOrPrecision(string value)
    {
        var result = FxRate.Create(decimal.Parse(value, CultureInfo.InvariantCulture));

        Assert.True(result.IsFailure);
    }

    [Theory]
    [InlineData("0.00000001")]
    [InlineData("1.000000000")]
    [InlineData("9999999999.99999999")]
    public void Create_AcceptsBoundaryValuesAndTrailingZeros(string value)
    {
        var rate = decimal.Parse(value, CultureInfo.InvariantCulture);

        var result = FxRate.Create(rate);

        Assert.True(result.IsSuccess);
        Assert.Equal(rate, result.Value!.Value);
    }
}
