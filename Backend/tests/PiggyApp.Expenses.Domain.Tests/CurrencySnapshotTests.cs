using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Domain.Tests;

public sealed class CurrencySnapshotTests
{
    [Theory]
    [InlineData("PLN", 2)]
    [InlineData("JPY", 0)]
    [InlineData("KWD", 3)]
    [InlineData("CLF", 4)]
    public void Snapshot_preserves_supplied_currency_definition_without_a_local_catalog(
        string code, int precision)
    {
        var result = CurrencySnapshot.Create(code, precision);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal(code, result.Value!.Code.Value);
        Assert.Equal(precision, result.Value.Precision);
    }

    [Fact]
    public void Snapshot_normalizes_currency_code()
    {
        var result = CurrencySnapshot.Create(" kwd ", 3);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal("KWD", result.Value!.Code.Value);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void Snapshot_rejects_precision_outside_supported_storage_range(int precision)
    {
        var result = CurrencySnapshot.Create("KWD", precision);

        Assert.True(result.IsFailure);
        Assert.Equal("CurrencySnapshot.InvalidPrecision", result.Error!.Code);
    }

    [Theory]
    [InlineData("", "CurrencyCode.Required")]
    [InlineData("PL", "CurrencyCode.InvalidLength")]
    [InlineData("PL1", "CurrencyCode.InvalidFormat")]
    public void Snapshot_rejects_invalid_currency_code(string code, string expectedError)
    {
        var result = CurrencySnapshot.Create(code, 2);

        Assert.True(result.IsFailure);
        Assert.Equal(expectedError, result.Error!.Code);
    }
}
