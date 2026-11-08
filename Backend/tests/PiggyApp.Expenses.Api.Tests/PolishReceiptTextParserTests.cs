using System.Globalization;
using PiggyApp.Shared.Integrations.Ocr.Services.Google;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class PolishReceiptTextParserTests
{
    [Fact]
    public void PolishFiscalReceipt_ExtractsWeightedItemsAndSkipsTaxAndPaymentSummary()
    {
        var result = PolishReceiptTextParser.Parse("""
            SKLEP SPOŻYWCZY
            ul. Długa 42
            NIP 123-456-78-90
            2018-08-14 17:21
            PARAGON FISKALNY
            Ser żółty 0.500kg*11.90 5.95B
            Jabłka 3.000*4.40 13.20D
            Gruszki 2.000kg*7.50 15.00C
            SPRZEDAŻ OPODATKOWANA A 34,15
            PTU A 23% 6,39
            SUMA PTU 6,39
            SUMA PLN 34,15
            GOTÓWKA 50,00
            RESZTA 15,85
            DZIĘKUJEMY ZA ZAKUPY
            """);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal("PLN", result.Data!.CurrencyCode);
        Assert.Equal(new DateOnly(2018, 8, 14), result.Data.Date);
        Assert.False(result.Data.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => Assert.Equal(("Ser żółty", 0.5m, 11.90m, 5.95m), (item.Name, item.Quantity, item.UnitPrice, item.Total)),
            item => Assert.Equal(("Jabłka", 3m, 4.40m, 13.20m), (item.Name, item.Quantity, item.UnitPrice, item.Total)),
            item => Assert.Equal(("Gruszki", 2m, 7.50m, 15m), (item.Name, item.Quantity, item.UnitPrice, item.Total)));
    }

    [Fact]
    public void WrappedLines_CommaDecimalsAndDiscount_ArePreservedUnderEnglishCulture()
    {
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            var result = PolishReceiptTextParser.Parse("""
                PARAGON FISKALNY
                Ser żółty
                0,500 kg × 11,90
                5,95 B
                Mleko 3,2% 1l
                2 szt. x 4,99 9,98A
                Rabat 10% -1,00A
                SUMA
                14,93 zł
                8.11.2026 09:00
                """);

            Assert.True(result.IsSuccess, result.Error?.Message);
            Assert.Equal(new DateOnly(2026, 11, 8), result.Data!.Date);
            Assert.Equal("PLN", result.Data.CurrencyCode);
            Assert.Equal(3, result.Data.Items.Count);
            Assert.Equal("Mleko 3,2% 1l", result.Data.Items[1].Name);
            Assert.Equal(-1m, result.Data.Items[2].Total);
            Assert.Null(result.Data.Items[2].Quantity);
            Assert.Null(result.Data.Items[2].UnitPrice);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Fact]
    public void SimpleAmounts_KeepUnknownQuantityAndUnitPriceNullAndPreserveZero()
    {
        var result = PolishReceiptTextParser.Parse("""
            PARAGON FISKALNY
            Chleb 5,00 A
            Próbka 0,00B
            SUMA PLN 5,00
            """);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.All(result.Data!.Items, item =>
        {
            Assert.Null(item.Quantity);
            Assert.Null(item.UnitPrice);
        });
        Assert.Equal(0m, result.Data.Items[1].Total);
        Assert.Null(result.Data.Date);
        Assert.True(result.Data.RequiresReview);
    }

    [Fact]
    public void WithoutFiscalMarker_ParsesExplicitItemAndLeavesUnknownCurrencyNull()
    {
        var result = PolishReceiptTextParser.Parse("Chleb 1 x 5,00 5,00A");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Null(result.Data!.CurrencyCode);
        Assert.Equal("Chleb", Assert.Single(result.Data.Items).Name);
    }

    [Theory]
    [InlineData("2026-11-08")]
    [InlineData("08.11.2026")]
    [InlineData("8/11/2026")]
    public void SupportedDateFormats_AreCalendarDates(string date)
    {
        var result = PolishReceiptTextParser.Parse($"{date} 23:59\nPARAGON FISKALNY\nChleb 5,00A");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal(new DateOnly(2026, 11, 8), result.Data!.Date);
    }

    [Theory]
    [InlineData("31.02.2026")]
    [InlineData("08.11.2026\n09.11.2026")]
    public void InvalidOrAmbiguousDates_RemainNull(string date)
    {
        var result = PolishReceiptTextParser.Parse($"{date}\nPARAGON FISKALNY\nChleb 5,00A");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Null(result.Data!.Date);
    }

    [Fact]
    public void SpaceGroupedAmountsAndPositivePrintedDiscount_AreRead()
    {
        var result = PolishReceiptTextParser.Parse("""
            PARAGON FISKALNY
            Produkt 2 x 1 250,00 2 500,00A
            Rabat 5,00
            DO ZAPŁATY 2 495,00 PLN
            """);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal(2500m, result.Data!.Items[0].Total);
        Assert.Equal(-5m, result.Data.Items[1].Total);
    }

    [Fact]
    public void FractionalQuantity_UsesPrintedTwoDecimalRounding()
    {
        var result = PolishReceiptTextParser.Parse("PARAGON FISKALNY\nJabłka 0,375kg*11,99 4,50B\nSUMA 4,50");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal(0.375m, Assert.Single(result.Data!.Items).Quantity);
    }

    [Fact]
    public void PhysicalWordRows_NormalizeDecimalSpacesAndPreserveProductSizes()
    {
        var result = PolishReceiptTextParser.Parse("""
            PARAGON FISKALNY
            Mleko 3,20% 1 x 4 , 99 4 , 99 B
            Woda 0,75l 1 x 2 , 00 2 , 00 A
            SUMA 6 , 99 zl
            """);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal("PLN", result.Data!.CurrencyCode);
        Assert.Equal("Mleko 3,20%", result.Data.Items[0].Name);
        Assert.Equal("Woda 0,75l", result.Data.Items[1].Name);
        Assert.Equal(6.99m, result.Data.Items.Sum(item => item.Total));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("PARAGON FISKALNY\nSUMA PLN 10,00\nGOTÓWKA 10,00")]
    [InlineData("PARAGON FISKALNY\nChleb 5,00A\nPARAGON FISKALNY\nMleko 4,00A")]
    [InlineData("PARAGON FISKALNY\nChleb 5,00A\nSUMA PLN 5,00\nEUR 1,00")]
    public void MissingOrAmbiguousReceiptIdentity_IsRejectedWithoutPartialData(string? text)
    {
        var result = PolishReceiptTextParser.Parse(text);

        Assert.IsType<UnprocessableEntity>(result.Error);
        Assert.Null(result.Data);
    }

    [Theory]
    [InlineData("Jabłka 3 x 4,40 13,30A", "Jabłka")]
    [InlineData("Jabłka 3 x ?,?? 13,20A", "Jabłka")]
    [InlineData("Chleb 0 x 5,00 0,00A", "Chleb")]
    [InlineData("Chleb -5,00A", "Chleb")]
    [InlineData("Chleb - 5,00A", "Chleb")]
    [InlineData("Chleb -1 x 5,00 5,00A", "Chleb")]
    [InlineData("Chleb - 1 x 5,00 5,00A", "Chleb")]
    [InlineData("Produkt 99999999999999999999999999 x 99999999999999999,00 10,00A", "Produkt")]
    public void UnusableItemAmounts_PreserveTheNameForManualEntry(string line, string name)
    {
        var result = PolishReceiptTextParser.Parse($"PARAGON FISKALNY\n{line}");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        var item = Assert.Single(result.Data.Items);
        Assert.Equal(name, item.Name);
        Assert.Null(item.Total);
        Assert.Null(item.Quantity);
        Assert.Null(item.UnitPrice);
    }

    [Theory]
    [InlineData("SUMA 10,00")]
    [InlineData("SUMA PLN ?,??")]
    [InlineData("SUMA 5,0")]
    [InlineData("SUMA 5,00\nDO ZAPŁATY 6,00")]
    public void UnverifiedReceiptTotal_PreservesTheReadableItemAndRequestsReview(string footer)
    {
        var result = PolishReceiptTextParser.Parse($"PARAGON FISKALNY\nChleb 1 x 5,00 5,00A\n{footer}");

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        var item = Assert.Single(result.Data.Items);
        Assert.Equal("Chleb", item.Name);
        Assert.Equal(5m, item.Total);
        Assert.Equal(1m, item.Quantity);
        Assert.Equal(5m, item.UnitPrice);
    }
}
