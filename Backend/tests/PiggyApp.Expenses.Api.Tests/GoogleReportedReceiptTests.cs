using Google.Api.Gax.Grpc;
using Google.Cloud.Vision.V1;
using PiggyApp.Shared.Abstractions.Services.Ocr.Models;
using PiggyApp.Shared.Integrations.Ocr.Services.Google;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using Xunit;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class GoogleReportedReceiptTests
{
    // Exact OCR text supplied with the reported receipt; this is not a fabricated SDK response capture.
    private const string ReportedText = """
        ZETO Serwis
        ZETO Serwis
        ul.Oleska 7
        45-052 Opole
        NIP : 7453009977
        14-08-2018 H000156
        ## NIEFISKALNY ##
        Ser żółty 0.500kg 11.90 5.958
        Jabłka 3.000 4.40 13.200
        Gruszki 2.000kg 7.50 15.000
        RAZEM : 34.15
        SP.OP.B : 5.95 PTU 8.00 % 0.44
        SP.OP.D : 28.20 PTU 5.00 % 1.34
        SUMA PTU 1.78
        SUMA : PLN 34.15
        ## NIEFISKALNY ##
        F93 # 1 1.Katarzyna Buczek
        14-08-2018 09:14
        Gotówka : 34.15
        DZIĘKUJEMY I ZAPRASZAMY PONOWNIE
        """;

    [Fact]
    public async Task ReportedOcrText_ProducesTheThreePrintedItemsThroughGoogleReceiptParser()
    {
        var result = await new GoogleReceiptParser(new StubClient(ReportedText))
            .ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal("PLN", result.Data!.CurrencyCode);
        Assert.Equal(new DateOnly(2018, 8, 14), result.Data.Date);
        Assert.False(result.Data.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => AssertItem(item, "Ser żółty", 0.5m, 11.90m, 5.95m),
            item => AssertItem(item, "Jabłka", 3m, 4.40m, 13.20m),
            item => AssertItem(item, "Gruszki", 2m, 7.50m, 15m));
        Assert.Equal(34.15m, result.Data.Items.Sum(item => item.Total));
    }

    [Theory]
    [InlineData("Ser żółty 0.500kg 11.90 5.95B")]
    [InlineData("Ser żółty 0.500kg 11.90 5.958")]
    [InlineData("Ser żółty 0.500kg*11.90 5.958")]
    [InlineData("Ser żółty\n0.500kg 11.90\n5.958")]
    [InlineData("Ser żółty 0,500 kg 11,90 5,958")]
    public void LostMultiplicationAndMisreadTaxSuffix_AreResolvedUsingArithmeticAndPrintedTotal(string itemLine)
    {
        var result = PolishReceiptTextParser.Parse($"## NIEFISKALNY ##\n{itemLine}\nSUMA PLN 5,95\n## NIEFISKALNY ##");

        Assert.True(result.IsSuccess, result.Error?.Message);
        AssertItem(Assert.Single(result.Data!.Items), "Ser żółty", 0.5m, 11.90m, 5.95m);
        Assert.False(result.Data.RequiresReview);
    }

    [Fact]
    public void CompactTaxRows_BeginTheFooterEvenWithoutRazemBeforeThem()
    {
        var result = PolishReceiptTextParser.Parse(ReportedText.Replace("RAZEM : 34.15", string.Empty));

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Equal(3, result.Data!.Items.Count);
        Assert.Equal(34.15m, result.Data.Items.Sum(item => item.Total));
    }

    [Fact]
    public void ThreeDecimalQuantity_IsPreservedWhenOnlyTotalSuffixIsRepaired()
    {
        var result = PolishReceiptTextParser.Parse("PARAGON FISKALNY\nSer 0.508kg 11.90 6.058\nSUMA PLN 6.05");

        Assert.True(result.IsSuccess, result.Error?.Message);
        AssertItem(Assert.Single(result.Data!.Items), "Ser", 0.508m, 11.90m, 6.05m);
    }

    [Theory]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg 11.90 5.958")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg*11.90 5.958")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg 11.90 5.958\nSUMA PLN 5.96")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg 11.90 5.968\nSUMA PLN 5.96")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg 11.90 5.9588\nSUMA PLN 5.95")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg 11.90 5.957\nSUMA PLN 5.95")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg 11.908 5.958\nSUMA PLN 5.95")]
    [InlineData("PARAGON FISKALNY\nSer 0.508kg 11.90 5.958\nSUMA PLN 5.95")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg 11.90 5.958B\nSUMA PLN 5.95")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg11.90 5.958\nSUMA PLN 5.95")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg 11.90 5.95B")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg ?,?? 5.95B\nSUMA PLN 5.95")]
    [InlineData("PARAGON FISKALNY\nSer 0.500kg ? 5.95B\nSUMA PLN 5.95")]
    public void UnverifiedOcrRepairs_PreserveOnlyTheNameWithoutInventingAmounts(string text)
    {
        var result = PolishReceiptTextParser.Parse(text);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        var item = Assert.Single(result.Data.Items);
        Assert.Equal("Ser", item.Name);
        Assert.Null(item.Quantity);
        Assert.Null(item.UnitPrice);
        Assert.Null(item.Total);
    }

    [Fact]
    public void ConflictingPrintedTotals_DoNotAuthorizeOcrRepairs()
    {
        var result = PolishReceiptTextParser.Parse(ReportedText.Replace("RAZEM : 34.15", "RAZEM : 34.16"));

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.True(result.Data!.RequiresReview);
        Assert.Equal(new[] { "Ser żółty", "Jabłka", "Gruszki" }, result.Data.Items.Select(item => item.Name));
        Assert.All(result.Data.Items, item =>
        {
            Assert.Null(item.Quantity);
            Assert.Null(item.UnitPrice);
            Assert.Null(item.Total);
        });
    }

    [Theory]
    [InlineData("## NIEFISKALNY ##\nChleb 1 x 5,00 5,00A\n## NIEFISKALNY ##\nMleko 1 x 4,00 4,00A\nSUMA 9,00")]
    [InlineData("## NIEFISKALNY ##\nChleb 1 x 5,00 5,00A\nSUMA 5,00\n## NIEFISKALNY ##\nMleko 1 x 4,00 4,00A")]
    [InlineData("## NIEFISKALNY ##\nChleb 1 x 5,00 5,00A\nSUMA 5,00\n## NIEFISKALNY ##\nMleko\n4,00A")]
    [InlineData("## NIEFISKALNY ##\nChleb 1 x 5,00 5,00A\nSUMA 5,00\n## NIEFISKALNY ##\nMleko 1 x 5,00 5,00A\nSUMA 5,00")]
    public void AnotherNonFiscalPurchaseSection_IsNotSilentlyDropped(string text)
    {
        var result = PolishReceiptTextParser.Parse(text);

        Assert.IsType<UnprocessableEntity>(result.Error);
        Assert.Null(result.Data);
    }

    [Fact]
    public void ProductSizeWithOnlyOnePrice_RemainsATotalOnlyItem()
    {
        var result = PolishReceiptTextParser.Parse("PARAGON FISKALNY\nWoda 0,75l 2,00A\nSUMA PLN 2,00");

        Assert.True(result.IsSuccess, result.Error?.Message);
        var item = Assert.Single(result.Data!.Items);
        Assert.Equal("Woda 0,75l", item.Name);
        Assert.Equal(2m, item.Total);
        Assert.Null(item.Quantity);
        Assert.Null(item.UnitPrice);
    }

    [Theory]
    [InlineData("Gotówka :", "5,00")]
    [InlineData("Karta", "PLN 5,00")]
    [InlineData("Reszta", "0,00 PLN")]
    public void WrappedPaymentAfterClosingMarker_IsNotAnotherPurchase(string label, string amount)
    {
        var result = PolishReceiptTextParser.Parse(
            $"## NIEFISKALNY ##\nChleb 1 x 5,00 5,00A\nSUMA PLN 5,00\n## NIEFISKALNY ##\n{label}\n{amount}");

        Assert.True(result.IsSuccess, result.Error?.Message);
        AssertItem(Assert.Single(result.Data!.Items), "Chleb", 1m, 5m, 5m);
    }

    private static void AssertItem(ReceiptItem item, string name, decimal quantity, decimal price, decimal total)
    {
        Assert.Equal(name, item.Name);
        Assert.Equal(quantity, item.Quantity);
        Assert.Equal(price, item.UnitPrice);
        Assert.Equal(total, item.Total);
    }

    private sealed class StubClient(string text) : ImageAnnotatorClient
    {
        public override Task<BatchAnnotateImagesResponse> BatchAnnotateImagesAsync(
            BatchAnnotateImagesRequest request, CallSettings? callSettings = null) =>
            Task.FromResult(new BatchAnnotateImagesResponse
            {
                Responses = { new AnnotateImageResponse { FullTextAnnotation = new TextAnnotation { Text = text } } }
            });
    }
}
