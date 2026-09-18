using System.Globalization;
using PiggyApp.Expenses.Domain.ValueObjects;
using Xunit;

namespace PiggyApp.Expenses.Domain.Tests;

public sealed class AmountTests
{
    [Theory]
    [InlineData("-0.0001", "Amount.OutOfRange")]
    [InlineData("1000000000000000", "Amount.OutOfRange")]
    [InlineData("0.00001", "Amount.TooManyFractionalDigits")]
    public void Create_RejectsUnstorableValues(string value, string errorCode)
    {
        var result = Amount.Create(Parse(value));

        Assert.Equal(errorCode, result.Error?.Code);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    [InlineData(29)]
    public void Create_RejectsUnsupportedPrecision(int precision)
    {
        var result = Amount.Create(1m, precision);

        Assert.Equal("Amount.InvalidPrecision", result.Error?.Code);
    }

    [Theory]
    [InlineData("0.1", 0)]
    [InlineData("1.001", 2)]
    [InlineData("1.00001", 4)]
    public void Create_RejectsValueThatWouldRequireCurrencyRounding(string value, int precision)
    {
        var result = Amount.Create(Parse(value), precision);

        Assert.Equal("Amount.TooManyFractionalDigits", result.Error?.Code);
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("0.0000", 2)]
    [InlineData("1.0000", 0)]
    [InlineData("1.2300", 2)]
    [InlineData("999999999999999.9999", 4)]
    public void Create_AcceptsZeroBoundariesAndTrailingZeros(string value, int precision)
    {
        var expected = Parse(value);

        var result = Amount.Create(expected, precision);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value!.Value);
    }

    [Fact]
    public void Equality_DependsOnNumericValueNotValidationPrecisionOrTrailingZeros()
    {
        var currencyValidated = Amount.Create(1.23m, 2).Value!;
        var storageValidated = Amount.Create(1.2300m).Value!;

        Assert.Equal(currencyValidated, storageValidated);
        Assert.True(currencyValidated == storageValidated);
        Assert.Equal(currencyValidated.GetHashCode(), storageValidated.GetHashCode());
        Assert.Contains(storageValidated, new HashSet<Amount> { currencyValidated });
    }

    [Fact]
    public void Create_StorageValidationDoesNotReplaceCurrencyValidation()
    {
        Assert.True(Amount.Create(1.2345m).IsSuccess);
        Assert.True(Amount.Create(1.2345m, 2).IsFailure);
    }

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
