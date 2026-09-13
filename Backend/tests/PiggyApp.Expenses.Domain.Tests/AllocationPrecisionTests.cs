using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItemAllocations;

namespace PiggyApp.Expenses.Domain.Tests;

public sealed class AllocationPrecisionTests
{
    [Theory]
    [InlineData(0, 4)]
    [InlineData(4, 0)]
    [InlineData(2, 3)]
    public void Precision_preserves_independent_currency_scales(int originalScale, int threadScale)
    {
        var result = AllocationPrecision.Create(originalScale, threadScale);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal(originalScale, result.Value!.OriginalCurrencyScale);
        Assert.Equal(threadScale, result.Value.ThreadCurrencyScale);
    }

    [Theory]
    [InlineData(-1, 2, "AllocationPrecision.InvalidOriginalCurrencyScale")]
    [InlineData(5, 2, "AllocationPrecision.InvalidOriginalCurrencyScale")]
    [InlineData(2, -1, "AllocationPrecision.InvalidThreadCurrencyScale")]
    [InlineData(2, 5, "AllocationPrecision.InvalidThreadCurrencyScale")]
    public void Precision_rejects_scales_outside_supported_storage_range(
        int originalScale, int threadScale, string expectedError)
    {
        var result = AllocationPrecision.Create(originalScale, threadScale);

        Assert.True(result.IsFailure);
        Assert.Equal(expectedError, result.Error!.Code);
    }
}
