using PiggyApp.Shared.Abstractions.Services.Ocr.Models;
using PiggyApp.Shared.Integrations.Ocr.Services.Google;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class GooglePartialReceiptTests
{
    [Theory]
    [InlineData("Ser żółty 0,500kg*?,?? 5,95B")]
    [InlineData("Ser żółty 0,500kg*11,90 5,96B")]
    [InlineData("Ser żółty\n0,500kg*?,??\n5,95B")]
    [InlineData("Ser żółty\n0,500kg*11,90\n5,96B")]
    public void UnreadableItemBetweenValidItems_KeepsBothNeighborsAndTheIncompleteName(string unreadable)
    {
        var result = PolishReceiptTextParser.Parse($"""
            PARAGON FISKALNY
            Mleko 2 x 4,99 9,98B
            {unreadable}
            Chleb 1 x 5,00 5,00A
            SUMA PLN 20,93
            """);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => Assert.Equal(new ReceiptItem("Mleko", 9.98m, 2m, 4.99m), item),
            item => AssertNameOnly(item, "Ser żółty"),
            item => Assert.Equal(new ReceiptItem("Chleb", 5m, 1m, 5m), item));
    }

    [Fact]
    public void NameOnlyRow_IsNotMergedIntoTheFollowingCompleteProduct()
    {
        var result = PolishReceiptTextParser.Parse("""
            PARAGON FISKALNY
            Masło
            Chleb 1 x 5,00 5,00A
            SUMA PLN 10,00
            """);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => AssertNameOnly(item, "Masło"),
            item => Assert.Equal(new ReceiptItem("Chleb", 5m, 1m, 5m), item));
    }

    [Theory]
    [InlineData("7Days")]
    [InlineData("3Bit")]
    [InlineData("7 Days")]
    public void NumericBrandAfterNameOnlyRow_RemainsASeparateCompleteProduct(string name)
    {
        var result = PolishReceiptTextParser.Parse(
            $"PARAGON FISKALNY\nMasło\n{name} 1 x 2,00 2,00A\nSUMA PLN 7,00");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => AssertNameOnly(item, "Masło"),
            item => Assert.Equal(new ReceiptItem(name, 2m, 1m, 2m), item));
    }

    [Theory]
    [InlineData("7Days")]
    [InlineData("3Bit")]
    [InlineData("7 Days")]
    public void NumericBrandWithUnreadableAmounts_PreservesItsName(string name)
    {
        var result = PolishReceiptTextParser.Parse(
            $"PARAGON FISKALNY\n{name} 1 x ?,?? ?,??\nSUMA PLN ?,??");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        AssertNameOnly(Assert.Single(result.Data.Items), name);
    }

    [Fact]
    public void WrappedNumericBrand_IsSeparateFromPreviousNameAndJoinsItsOwnAmountRow()
    {
        var result = PolishReceiptTextParser.Parse(
            "PARAGON FISKALNY\nMasło\n7 Days\n1 x 2,00 2,00A\nSUMA PLN 7,00");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => AssertNameOnly(item, "Masło"),
            item => Assert.Equal(new ReceiptItem("7 Days", 2m, 1m, 2m), item));
    }

    [Fact]
    public void EntirelyUnreadableRow_IsSkippedWithoutLosingFollowingProducts()
    {
        var result = PolishReceiptTextParser.Parse("""
            PARAGON FISKALNY
            Mleko 2 x 4,99 9,98B
            ??? 1 x ?,?? ?,??
            Chleb 1 x 5,00 5,00A
            SUMA PLN 14,98
            """);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => Assert.Equal(new ReceiptItem("Mleko", 9.98m, 2m, 4.99m), item),
            item => Assert.Equal(new ReceiptItem("Chleb", 5m, 1m, 5m), item));
    }

    [Fact]
    public void OverflowInOneItem_DoesNotDiscardOtherProducts()
    {
        var result = PolishReceiptTextParser.Parse("""
            PARAGON FISKALNY
            Chleb 1 x 5,00 5,00A
            Produkt 99999999999999999999999999 x 99999999999999999,00 10,00A
            Mleko 2 x 4,99 9,98B
            SUMA PLN 24,98
            """);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => Assert.Equal(new ReceiptItem("Chleb", 5m, 1m, 5m), item),
            item => AssertNameOnly(item, "Produkt"),
            item => Assert.Equal(new ReceiptItem("Mleko", 9.98m, 2m, 4.99m), item));
    }

    [Theory]
    [InlineData("")]
    [InlineData("SUMA PLN 20,00")]
    [InlineData("SUMA PLN ?,??")]
    public void UnknownOrMismatchedGrandTotal_LeavesStrictlyRecognizedAmountsIntact(string footer)
    {
        var result = PolishReceiptTextParser.Parse($"""
            PARAGON FISKALNY
            Chleb 1 x 5,00 5,00A
            Mleko 2 x 4,99 9,98B
            {footer}
            """);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => Assert.Equal(new ReceiptItem("Chleb", 5m, 1m, 5m), item),
            item => Assert.Equal(new ReceiptItem("Mleko", 9.98m, 2m, 4.99m), item));
    }

    [Theory]
    [InlineData("Nieczytelny produkt")]
    [InlineData("??? 1 x ?,?? ?,??")]
    public void PartialReceipt_DoesNotAuthorizeNumericOcrCorrectionsEvenWhenKnownTotalsAddUp(string unreadable)
    {
        var result = PolishReceiptTextParser.Parse($"""
            PARAGON FISKALNY
            Ser 0.500kg 11.90 5.958
            {unreadable}
            Chleb 1 x 5,00 5,00A
            SUMA PLN 10,95
            """);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        AssertNameOnly(result.Data.Items.First(), "Ser");
        Assert.Equal(new ReceiptItem("Chleb", 5m, 1m, 5m), result.Data.Items.Last());
    }

    [Fact]
    public void OnlyAProductName_IsAReviewableDraft()
    {
        var result = PolishReceiptTextParser.Parse("PARAGON FISKALNY\nMasło\nSUMA PLN ?,??");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        AssertNameOnly(Assert.Single(result.Data.Items), "Masło");
    }

    [Fact]
    public void NonFiscalReceiptWithUnreadableGrandTotal_KeepsRecognizedItems()
    {
        var result = PolishReceiptTextParser.Parse("## NIEFISKALNY ##\nChleb 1 x 5,00 5,00A\nSUMA PLN ?,??\n## NIEFISKALNY ##");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Equal(new ReceiptItem("Chleb", 5m, 1m, 5m), Assert.Single(result.Data.Items));
    }

    [Fact]
    public void DiscountBeforeAnyPurchase_IsKeptWithoutAnUnverifiedAmount()
    {
        var result = PolishReceiptTextParser.Parse("PARAGON FISKALNY\nRabat -5,00\nChleb 1 x 10,00 10,00A\nSUMA PLN 5,00");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => AssertNameOnly(item, "Rabat"),
            item => Assert.Equal(new ReceiptItem("Chleb", 10m, 1m, 10m), item));
    }

    [Fact]
    public void PercentageOnlyDiscount_IsKeptForManualReview()
    {
        var result = PolishReceiptTextParser.Parse("PARAGON FISKALNY\nChleb 1 x 5,00 5,00A\nRabat 10%\nSUMA PLN 5,00");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Equal(new ReceiptItem("Chleb", 5m, 1m, 5m), result.Data.Items[0]);
        var discount = Assert.Single(result.Data.Items.Skip(1));
        Assert.StartsWith("Rabat", discount.Name);
        Assert.Null(discount.Total);
        Assert.Null(discount.Quantity);
        Assert.Null(discount.UnitPrice);
    }

    [Fact]
    public void WithoutAnyReadableProductName_ReturnsUnprocessableEntity()
    {
        var result = PolishReceiptTextParser.Parse("PARAGON FISKALNY\n12345 9,99\n??? 1 x ?,?? ?,??\nSUMA PLN 9,99");

        Assert.IsType<UnprocessableEntity>(result.Error);
        Assert.Null(result.Data);
    }

    private static void AssertNameOnly(ReceiptItem item, string name)
    {
        Assert.Equal(name, item.Name);
        Assert.Null(item.Total);
        Assert.Null(item.Quantity);
        Assert.Null(item.UnitPrice);
    }
}
