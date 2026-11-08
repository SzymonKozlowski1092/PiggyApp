using System.Globalization;
using System.Text.Json;
using Azure;
using Azure.AI.DocumentIntelligence;
using PiggyApp.Shared.Integrations.Ocr.Services.Azure;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using Xunit;
using static Azure.AI.DocumentIntelligence.DocumentIntelligenceModelFactory;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class AzureReceiptParserTests
{
    [Fact]
    public async Task ValidReceipt_MapsFieldsAndForwardsImageModelAndCancellation()
    {
        byte[] photo = [1, 2, 3, 4];
        using var cancellation = new CancellationTokenSource();
        var transport = new StubClient
        {
            Result = ResultFor(Fields(
                ("Items", List(Item("Milk", 9.98, "pln", 2, 4.99), Item("Discount", -1, "PLN"))),
                ("Total", Currency(8.98, "PLN")),
                ("TransactionDate", DocumentField(DocumentFieldType.Date,
                    valueDate: new DateTimeOffset(2026, 10, 24, 0, 0, 0, TimeSpan.FromHours(2))))))
        };
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pl-PL");
            var result = await new AzureReceiptParser(transport).ParseReceiptAsync(photo, cancellation.Token);

            Assert.True(result.IsSuccess);
            Assert.Equal("PLN", result.Data!.CurrencyCode);
            Assert.Equal(new DateOnly(2026, 10, 24), result.Data.Date);
            Assert.Collection(result.Data.Items,
                item =>
                {
                    Assert.Equal("Milk", item.Name);
                    Assert.Equal(9.98m, item.Total);
                    Assert.Equal(2m, item.Quantity);
                    Assert.Equal(4.99m, item.UnitPrice);
                },
                item =>
                {
                    Assert.Equal("Discount", item.Name);
                    Assert.Equal(-1m, item.Total);
                    Assert.Null(item.Quantity);
                    Assert.Null(item.UnitPrice);
                });
            Assert.Equal(photo, transport.Photo!.ToArray());
            Assert.Equal("prebuilt-receipt", transport.ModelId);
            Assert.Equal(WaitUntil.Completed, transport.WaitUntil);
            Assert.Equal(cancellation.Token, transport.CancellationToken);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Fact]
    public async Task MissingOptionalFields_AreNullAndZeroTotalIsPreserved()
    {
        var transport = new StubClient { Result = ResultForItems(Item("Free sample", 0)) };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Data!.CurrencyCode);
        Assert.Null(result.Data.Date);
        var item = Assert.Single(result.Data.Items);
        Assert.Equal(0m, item.Total);
        Assert.Null(item.Quantity);
        Assert.Null(item.UnitPrice);
        Assert.True(result.Data.RequiresReview);
    }

    [Fact]
    public async Task CompleteReceipt_DoesNotRequireReview()
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(("Items", List(Item("Milk", 9.98, "PLN", 2, 4.99))),
                ("Total", Currency(9.98, "PLN"))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.False(result.Data!.RequiresReview);
        AssertReceiptLine(Assert.Single(result.Data.Items), "Milk", 2m, 4.99m, 9.98m);
    }

    [Fact]
    public async Task PartialReceipt_PreservesValidAndNameOnlyItemsAndSkipsUnreadableNames()
    {
        var transport = new StubClient
        {
            Result = ResultForItems(
                Item("Milk", 9.98, "PLN", 2, 4.99),
                DocumentField(DocumentFieldType.Dictionary, valueDictionary: Fields(("Description", Text("Bread")))),
                Text("unrecognized item"),
                DocumentField(DocumentFieldType.Dictionary, valueDictionary: Fields(("TotalPrice", Currency(3, "PLN")))),
                Item("Sample", 0, "PLN", 1, 0))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data!.RequiresReview);
        Assert.Collection(result.Data.Items,
            item => AssertReceiptLine(item, "Milk", 2m, 4.99m, 9.98m),
            item =>
            {
                Assert.Equal("Bread", item.Name);
                Assert.Null(item.Total);
                Assert.Null(item.UnitPrice);
                Assert.Null(item.Quantity);
            },
            item => AssertReceiptLine(item, "Sample", 1m, 0m, 0m));
    }

    [Fact]
    public async Task InconsistentItemArithmetic_ClearsUncertainOperandsAndKeepsOtherItems()
    {
        var transport = new StubClient
        {
            Result = ResultForItems(Item("Milk", 9.98, "PLN", 2, 4.99), Item("Bread", 5, "PLN", 2, 7))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data!.RequiresReview);
        AssertReceiptLine(result.Data.Items[0], "Milk", 2m, 4.99m, 9.98m);
        Assert.Equal("Bread", result.Data.Items[1].Name);
        Assert.Equal(5m, result.Data.Items[1].Total);
        Assert.Null(result.Data.Items[1].UnitPrice);
        Assert.Null(result.Data.Items[1].Quantity);
    }

    [Fact]
    public async Task ReceiptTotalMismatch_KeepsRecognizedItemsAndRequiresReview()
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(("Items", List(Item("Milk", 9.98, "PLN", 2, 4.99))),
                ("Total", Currency(20, "PLN"))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data!.RequiresReview);
        AssertReceiptLine(Assert.Single(result.Data.Items), "Milk", 2m, 4.99m, 9.98m);
    }

    [Fact]
    public async Task SkippedItem_DoesNotMisalignRawFieldsDuringPolishReconciliation()
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(("Items", List(Text("unreadable"),
                    MisclassifiedItem("Jabłka", "Jabłka 3.000*4.40 13.20D", 13200, 3000))),
                ("Total", RawCurrency(13.20, "13.20"))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data!.RequiresReview);
        AssertReceiptLine(Assert.Single(result.Data.Items), "Jabłka", 3m, 4.40m, 13.20m);
    }

    [Fact]
    public async Task MissingTotal_PreventsUnverifiedReconciliationButKeepsThePartialDraft()
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(("Items", List(
                    MisclassifiedItem("Jabłka", "Jabłka 3.000*4.40 13.20D", 13200, 3000),
                    DocumentField(DocumentFieldType.Dictionary, valueDictionary: Fields(("Description", Text("Bread")))))),
                ("Total", RawCurrency(13.20, "13.20"))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data!.RequiresReview);
        Assert.Equal(13200m, result.Data.Items[0].Total);
        Assert.Null(result.Data.Items[0].Quantity);
        Assert.Equal("Bread", result.Data.Items[1].Name);
        Assert.Null(result.Data.Items[1].Total);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task PolishWeightedReceipt_ReconcilesMisclassifiedFieldsUsingPrintedArithmeticAndReceiptTotal(
        bool useSpans, bool taxLettersReadAsZero)
    {
        // Representative Azure fields based on the reported receipt, not a recorded Azure response.
        string[] names = ["Ser żółty", "Jabłka", "Gruszki"];
        string[] lines =
        [
            "Ser żółty 0.500kg*11.90 5.95B",
            taxLettersReadAsZero ? "Jabłka 3.000*4.40 13.200" : "Jabłka 3.000*4.40 13.20D",
            taxLettersReadAsZero ? "Gruszki 2.000kg*7.50 15.000" : "Gruszki 2.000kg*7.50 15.00C"
        ];
        double[] wrongTotals = [5.95, 13200, 15000];
        double[] wrongPrices = [0.5, 3000, 2];
        var content = "Sklep 🛒\n" + string.Join('\n', lines) + "\nSUMA: PLN 34.15";
        var items = lines.Select((line, index) => MisclassifiedItem(
            names[index], useSpans ? null : line, wrongTotals[index], wrongPrices[index],
            spans: useSpans ? [DocumentSpan(content.IndexOf(line, StringComparison.Ordinal), line.Length)] : null)).ToArray();
        var transport = new StubClient
        {
            Result = ResultFor(Fields(
                ("Items", List(items)),
                ("Total", RawCurrency(34150, "PLN 34.15")),
                ("TransactionDate", DocumentField(DocumentFieldType.Date,
                    valueDate: new DateTimeOffset(2018, 8, 14, 0, 0, 0, TimeSpan.FromHours(2))))), content)
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("PLN", result.Data!.CurrencyCode);
        Assert.Equal(new DateOnly(2018, 8, 14), result.Data.Date);
        Assert.Collection(result.Data.Items,
            item => AssertReceiptLine(item, "Ser żółty", 0.5m, 11.90m, 5.95m),
            item => AssertReceiptLine(item, "Jabłka", 3m, 4.40m, 13.20m),
            item => AssertReceiptLine(item, "Gruszki", 2m, 7.50m, 15m));
        Assert.Equal(34.15m, result.Data.Items.Sum(item => item.Total));
        Assert.False(result.Data.RequiresReview);
    }

    [Fact]
    public async Task PolishReceipt_CommaDecimalsAndWrappedContent_AreReadWithoutChangingOtherItems()
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(
                ("Items", List(
                    MisclassifiedItem("Ser żółty", "Ser  żółty\n0,500 kg × 11,90\n5,95 B", 5950, 0.5),
                    Item("Chleb", 10, "PLN", 2, 5))),
                ("Total", RawCurrency(15.95, "15,95 PLN"))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Collection(result.Data!.Items,
            item => AssertReceiptLine(item, "Ser żółty", 0.5m, 11.90m, 5.95m),
            item => AssertReceiptLine(item, "Chleb", 2m, 5m, 10m));
    }

    [Theory]
    [InlineData("Jabłka 3.000*4.40 13.20D", "14.20", 14.20)]
    [InlineData("Jabłka 3.000*4.40 13.30D", "13.30", 13.30)]
    [InlineData("Gruszki 3.000*4.40 13.20D", "13.20", 13.20)]
    [InlineData("Jabłka 3.000*4.40 13200", "13.20", 13.20)]
    [InlineData("Jabłka 3*4,400 13,200", "13200.00", 13200)]
    [InlineData("Jabłka 3.000*4.40 13.20D", "13,200", 13200)]
    [InlineData("Jabłka 3.000*4.40 13.20D", "1,320.00", 1320)]
    [InlineData("Jabłka 3.000*4.40 13.20D\nGruszki 2.000*7.50 15.00C", "28.20", 28.20)]
    [InlineData("Jabłka 9999999999999999999999999999*99.00 13.20D", "13.20", 13.20)]
    public async Task UnverifiedRawNumbers_DoNotSilentlyReplaceAzureFields(
        string rawLine, string rawTotal, double receiptTotal)
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(
                ("Items", List(MisclassifiedItem("Jabłka", rawLine, 13200, 3000))),
                ("Total", RawCurrency(receiptTotal, rawTotal))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data!.Items);
        Assert.Equal(13200m, item.Total);
        Assert.Equal(3000m, item.UnitPrice);
        Assert.Null(item.Quantity);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("EUR")]
    public async Task NonPolishOrUnidentifiedCurrency_DoesNotUsePolishDecimalRules(string? currency)
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(
                ("Items", List(MisclassifiedItem("Jabłka", "Jabłka 3.000*4.40 13.20D", 13200, 3000, currency))),
                ("Total", RawCurrency(13.20, "13.20", currency))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data!.Items);
        Assert.Equal(13200m, item.Total);
        Assert.Null(item.Quantity);
    }

    [Theory]
    [InlineData(-1, 35)]
    [InlineData(0, int.MaxValue)]
    [InlineData(500, 35)]
    [InlineData(0, 0)]
    public async Task MissingItemContentAndInvalidSpans_DoNotSearchOtherReceiptText(int offset, int length)
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(
                ("Items", List(MisclassifiedItem("Jabłka", null, 13200, 3000,
                    spans: [DocumentSpan(offset, length)]))),
                ("Total", RawCurrency(13.20, "13.20"))), "Jabłka 3.000*4.40 13.20D")
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data!.Items);
        Assert.Equal(13200m, item.Total);
        Assert.Null(item.Quantity);
    }

    [Fact]
    public async Task MissingReceiptTotal_DoesNotApplyUnconfirmedLineCorrections()
    {
        var transport = new StubClient
        {
            Result = ResultForItems(MisclassifiedItem("Jabłka", "Jabłka 3.000*4.40 13.20D", 13200, 3000))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data!.Items);
        Assert.Equal(13200m, item.Total);
        Assert.Null(item.Quantity);
    }

    [Theory]
    [InlineData(2, 5, 2, 5)]
    [InlineData(2, 1, 1, 10)]
    public async Task RawArithmetic_ReplacesInconsistentFieldsButPreservesEquallyValidStructuredAmounts(
        double quantity, double price, decimal expectedQuantity, decimal expectedPrice)
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(
                ("Items", List(Item("Produkt", 10, "PLN", quantity, price, "Produkt 1*10.00 10.00"))),
                ("Total", RawCurrency(10, "10.00"))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        AssertReceiptLine(Assert.Single(result.Data!.Items), "Produkt", expectedQuantity, expectedPrice, 10m);
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(23, -2)]
    public async Task TransactionDate_PreservesCalendarDayAcrossUtcDateBoundaries(int hour, int offsetHours)
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(
                ("Items", List(Item("Milk", 4.99))),
                ("TransactionDate", DocumentField(DocumentFieldType.Date,
                    valueDate: new DateTimeOffset(2026, 10, 24, hour, 30, 0, TimeSpan.FromHours(offsetHours))))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(new DateOnly(2026, 10, 24), result.Data!.Date);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TransactionDate_WithMissingValueOrWrongType_IsNull(bool wrongFieldType)
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(
                ("Items", List(Item("Milk", 4.99))),
                ("TransactionDate", wrongFieldType ? Text("2026-10-24") : DocumentField(DocumentFieldType.Date))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Data!.Date);
    }

    public static TheoryData<double, decimal> Quantities => new()
    {
        { 0.375, 0.375m },
        { 1.25, 1.25m },
        { 2147483648d, 2147483648m }
    };

    [Theory]
    [MemberData(nameof(Quantities))]
    public async Task FractionalAndLargeQuantities_ArePreserved(double quantity, decimal expectedQuantity)
    {
        var transport = new StubClient { Result = ResultForItems(Item("Apples", 3.75, quantity: quantity)) };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data!.Items);
        Assert.Equal(expectedQuantity, item.Quantity);
        Assert.Equal(3.75m, item.Total);
    }

    [Fact]
    public async Task Int64Quantity_IsPreservedExactlyWithoutFloatingPointConversion()
    {
        var item = DocumentField(DocumentFieldType.Dictionary, valueDictionary: Fields(
            ("Description", Text("Bulk goods")),
            ("TotalPrice", Currency(10)),
            ("Quantity", DocumentField(DocumentFieldType.Int64, valueInt64: long.MaxValue))));
        var transport = new StubClient { Result = ResultForItems(item) };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(9223372036854775807m, Assert.Single(result.Data!.Items).Quantity);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.MaxValue)]
    public async Task UnrepresentableQuantity_IsNullWithoutChangingTheTotal(double quantity)
    {
        var transport = new StubClient { Result = ResultForItems(Item("Apples", 3.75, quantity: quantity)) };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data!.Items);
        Assert.Null(item.Quantity);
        Assert.Equal(3.75m, item.Total);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.MaxValue)]
    public async Task InvalidTotal_LeavesNameOnlyItemInsteadOfBecomingZero(double total)
    {
        var transport = new StubClient { Result = ResultForItems(Item("Milk", total)) };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data!.RequiresReview);
        var item = Assert.Single(result.Data.Items);
        Assert.Equal("Milk", item.Name);
        Assert.Null(item.Total);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.MaxValue)]
    public async Task InvalidOptionalPrice_IsNull(double price)
    {
        var transport = new StubClient { Result = ResultForItems(Item("Milk", 4.99, price: price)) };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(Assert.Single(result.Data!.Items).UnitPrice);
    }

    [Theory]
    [InlineData("missing-items")]
    [InlineData("empty-items")]
    [InlineData("missing-name")]
    [InlineData("blank-name")]
    [InlineData("missing-total")]
    public async Task IncompleteReceipt_PreservesUsefulItemsUnlessThereAreNone(string fault)
    {
        var itemFields = new Dictionary<string, DocumentField>
        {
            ["Description"] = Text("Milk"),
            ["TotalPrice"] = Currency(4.99)
        };
        if (fault == "missing-name") itemFields.Remove("Description");
        if (fault == "blank-name") itemFields["Description"] = Text("   ");
        if (fault == "missing-total") itemFields.Remove("TotalPrice");
        var fields = fault == "missing-items"
            ? Fields()
            : Fields(("Items", fault == "empty-items"
                ? List()
                : List(Item("Valid item", 1), DocumentField(DocumentFieldType.Dictionary,
                    valueDictionary: DocumentFieldDictionary(itemFields)))));
        var transport = new StubClient { Result = ResultFor(fields) };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        if (fault is "missing-items" or "empty-items")
        {
            Assert.IsType<UnprocessableEntity>(result.Error);
            Assert.Null(result.Data);
            return;
        }

        Assert.True(result.IsSuccess);
        Assert.True(result.Data!.RequiresReview);
        Assert.Equal("Valid item", result.Data.Items[0].Name);
        Assert.Equal(1m, result.Data.Items[0].Total);
        if (fault == "missing-total")
        {
            Assert.Equal(2, result.Data.Items.Count);
            Assert.Equal("Milk", result.Data.Items[1].Name);
            Assert.Null(result.Data.Items[1].Total);
        }
        else
        {
            Assert.Single(result.Data.Items);
        }
    }

    [Fact]
    public async Task NoReadableNames_IsRejected()
    {
        var transport = new StubClient
        {
            Result = ResultForItems(Text("unreadable"),
                DocumentField(DocumentFieldType.Dictionary, valueDictionary: Fields(("TotalPrice", Currency(5)))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.IsType<UnprocessableEntity>(result.Error);
        Assert.Null(result.Data);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task DocumentCountOtherThanOne_IsRejected(int count)
    {
        var documents = Enumerable.Range(0, count).Select(_ => AnalyzedDocument(
            documentType: "receipt", fields: Fields(("Items", List(Item("Milk", 4.99))))));
        var transport = new StubClient { Result = AnalyzeResult(documents: documents) };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.IsType<UnprocessableEntity>(result.Error);
    }

    [Fact]
    public async Task CurrencyIsReadFromItemsWhenReceiptTotalIsAbsent()
    {
        var transport = new StubClient { Result = ResultForItems(Item("Milk", 4.99, "pln")) };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("PLN", result.Data!.CurrencyCode);
    }

    [Fact]
    public async Task CurrencyIsReadFromUnitPriceWhenOtherAmountsHaveNoCode()
    {
        var item = DocumentField(DocumentFieldType.Dictionary, valueDictionary: Fields(
            ("Description", Text("Milk")), ("TotalPrice", Currency(4.99)), ("Price", Currency(4.99, "PLN"))));
        var transport = new StubClient { Result = ResultForItems(item) };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("PLN", result.Data!.CurrencyCode);
    }

    [Fact]
    public async Task ConflictingCurrencies_AreRejected()
    {
        var transport = new StubClient
        {
            Result = ResultFor(Fields(("Items", List(Item("Milk", 4.99, "EUR"))), ("Total", Currency(4.99, "PLN"))))
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.IsType<UnprocessableEntity>(result.Error);
        Assert.Null(result.Data);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task NullOrEmptyPhoto_IsRejectedWithoutCallingAzure(bool nullPhoto)
    {
        var transport = new StubClient();

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync(nullPhoto ? null! : [], CancellationToken.None);

        Assert.IsType<BadRequest>(result.Error);
        Assert.Equal(0, transport.Calls);
    }

    [Theory]
    [InlineData(400, 422)]
    [InlineData(413, 422)]
    [InlineData(415, 422)]
    [InlineData(422, 422)]
    [InlineData(401, 502)]
    [InlineData(403, 502)]
    [InlineData(429, 502)]
    [InlineData(500, 502)]
    [InlineData(503, 502)]
    public async Task AzureFailure_IsMappedWithoutExposingProviderDetails(int upstreamStatus, int expectedStatus)
    {
        var transport = new StubClient { Failure = new RequestFailedException(upstreamStatus, "secret-provider-details") };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(expectedStatus, result.Error!.Status);
        Assert.DoesNotContain("secret-provider-details", result.Error.Message);
        Assert.Null(result.Data);
    }

    [Theory]
    [InlineData("http")]
    [InlineData("json")]
    [InlineData("timeout")]
    public async Task TransportOrResponseFailure_IsMappedToBadGateway(string failure)
    {
        var transport = new StubClient
        {
            Failure = failure switch
            {
                "http" => new HttpRequestException("secret-provider-details"),
                "json" => new JsonException("secret-provider-details"),
                _ => new TaskCanceledException("secret-provider-details")
            }
        };

        var result = await new AzureReceiptParser(transport).ParseReceiptAsync([1], CancellationToken.None);

        Assert.IsType<BadGateway>(result.Error);
        Assert.DoesNotContain("secret-provider-details", result.Error!.Message);
    }

    [Fact]
    public async Task AlreadyCancelledRequest_DoesNotCallAzure()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var transport = new StubClient();

        var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new AzureReceiptParser(transport).ParseReceiptAsync([1], cancellation.Token));

        Assert.Equal(cancellation.Token, exception.CancellationToken);
        Assert.Equal(0, transport.Calls);
    }

    [Fact]
    public async Task CancellationDuringAnalysis_IsPropagated()
    {
        using var cancellation = new CancellationTokenSource();
        var transport = new StubClient
        {
            BeforeResponse = cancellation.Cancel,
            Failure = new OperationCanceledException(cancellation.Token)
        };

        var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new AzureReceiptParser(transport).ParseReceiptAsync([1], cancellation.Token));

        Assert.Equal(cancellation.Token, exception.CancellationToken);
        Assert.Equal(1, transport.Calls);
    }

    private static DocumentFieldDictionary Fields(params (string Name, DocumentField Value)[] fields) =>
        DocumentFieldDictionary(fields.ToDictionary(field => field.Name, field => field.Value));

    private static DocumentField Text(string value) => DocumentField(DocumentFieldType.String, valueString: value);

    private static DocumentField Currency(double amount, string? code = null) =>
        DocumentField(DocumentFieldType.Currency, valueCurrency: CurrencyValue(amount: amount, currencyCode: code));

    private static DocumentField RawCurrency(double amount, string? content, string? code = "PLN") =>
        DocumentField(DocumentFieldType.Currency, content: content,
            valueCurrency: CurrencyValue(amount: amount, currencyCode: code));

    private static DocumentField MisclassifiedItem(string name, string? content, double total, double price,
        string? code = "PLN", IEnumerable<DocumentSpan>? spans = null) =>
        DocumentField(DocumentFieldType.Dictionary, content: content, spans: spans, valueDictionary: Fields(
            ("Description", Text(name)), ("TotalPrice", Currency(total, code)), ("Price", Currency(price, code))));

    private static void AssertReceiptLine(PiggyApp.Shared.Abstractions.Services.Ocr.Models.ReceiptItem item,
        string name, decimal quantity, decimal price, decimal total)
    {
        Assert.Equal(name, item.Name);
        Assert.Equal(quantity, item.Quantity);
        Assert.Equal(price, item.UnitPrice);
        Assert.Equal(total, item.Total);
    }

    private static DocumentField List(params DocumentField[] items) =>
        DocumentField(DocumentFieldType.List, valueList: items);

    private static DocumentField Item(string name, double total, string? currency = null, double? quantity = null,
        double? price = null, string? content = null)
    {
        var fields = new Dictionary<string, DocumentField> { ["Description"] = Text(name), ["TotalPrice"] = Currency(total, currency) };
        if (quantity.HasValue) fields["Quantity"] = DocumentField(DocumentFieldType.Double, valueDouble: quantity);
        if (price.HasValue) fields["Price"] = Currency(price.Value, currency);
        return DocumentField(DocumentFieldType.Dictionary, content: content, valueDictionary: DocumentFieldDictionary(fields));
    }

    private static AnalyzeResult ResultForItems(params DocumentField[] items) => ResultFor(Fields(("Items", List(items))));

    private static AnalyzeResult ResultFor(DocumentFieldDictionary fields, string? content = null) => AnalyzeResult(
        content: content, documents: [AnalyzedDocument(documentType: "receipt", fields: fields)]);

    private sealed class StubClient : DocumentIntelligenceClient
    {
        public AnalyzeResult Result { get; init; } = ResultForItems(Item("Milk", 4.99));
        public Exception? Failure { get; init; }
        public Action? BeforeResponse { get; init; }
        public int Calls { get; private set; }
        public WaitUntil WaitUntil { get; private set; }
        public string? ModelId { get; private set; }
        public BinaryData? Photo { get; private set; }
        public CancellationToken CancellationToken { get; private set; }

        public override Task<Operation<AnalyzeResult>> AnalyzeDocumentAsync(
            WaitUntil waitUntil, string modelId, BinaryData bytesSource, CancellationToken cancellationToken = default)
        {
            Calls++;
            WaitUntil = waitUntil;
            ModelId = modelId;
            Photo = bytesSource;
            CancellationToken = cancellationToken;
            BeforeResponse?.Invoke();
            return Failure is not null
                ? Task.FromException<Operation<AnalyzeResult>>(Failure)
                : Task.FromResult<Operation<AnalyzeResult>>(new CompletedOperation(Result));
        }
    }

    private sealed class CompletedOperation(AnalyzeResult result) : Operation<AnalyzeResult>
    {
        public override string Id => "test-analysis";
        public override AnalyzeResult Value => result;
        public override bool HasCompleted => true;
        public override bool HasValue => true;
        public override Response GetRawResponse() => throw new NotSupportedException();
        public override Response UpdateStatus(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public override ValueTask<Response> UpdateStatusAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
