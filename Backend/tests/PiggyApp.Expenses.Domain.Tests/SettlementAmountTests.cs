using System.Globalization;
using PiggyApp.Expenses.Domain.Entities;
using Xunit;

namespace PiggyApp.Expenses.Domain.Tests;

public sealed class SettlementAmountTests
{
    [Theory]
    [InlineData("0", "Settlement.AmountMustBeGreaterThanZero")]
    [InlineData("-1", "Settlement.AmountMustBeGreaterThanZero")]
    [InlineData("0.00001", "Amount.TooManyFractionalDigits")]
    [InlineData("1000000000000000", "Amount.OutOfRange")]
    public void Create_RejectsNonPositiveOrUnstorableAmount(string value, string errorCode)
    {
        var result = Settlement.Create(Guid.NewGuid(), "PLN", Guid.NewGuid(), Guid.NewGuid(),
            Guid.NewGuid(), decimal.Parse(value, CultureInfo.InvariantCulture));

        Assert.Equal(errorCode, result.Error?.Code);
    }

    [Theory]
    [InlineData("1.2300")]
    [InlineData("999999999999999.9999")]
    public void Create_PreservesValidAmount(string value)
    {
        var amount = decimal.Parse(value, CultureInfo.InvariantCulture);

        var result = Settlement.Create(Guid.NewGuid(), "PLN", Guid.NewGuid(), Guid.NewGuid(),
            Guid.NewGuid(), amount);

        Assert.True(result.IsSuccess);
        Assert.Equal(amount, result.Value!.AmountThreadCurrency.Value);
    }
}
