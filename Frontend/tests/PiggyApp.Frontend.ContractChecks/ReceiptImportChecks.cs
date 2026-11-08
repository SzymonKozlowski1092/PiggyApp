using System.Net;
using System.Text;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;
using PiggyApp.Frontend.Application.Expenses.Commands;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Expenses.Responses;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Presentation.Abstractions.Media;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;
using PiggyApp.Identity.API.Client.Extensions;

internal static class ReceiptImportChecks
{
    private static readonly byte[] Jpeg = [0xff, 0xd8, 0xff, 0xe0, 0x01, 0x00, 0xff, 0xd9];
    private static readonly byte[] Png = [0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a, 0x00];

    public static async Task<int> RunAsync()
    {
        var passed = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException(name);
            Console.WriteLine($"PASS {name}");
            passed++;
        }

        using (var fixture = new Fixture())
        {
            var editor = await fixture.NewEditorAsync();
            editor.ExpenseName = "Zakupy na kolację";
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            var boundary = fixture.Boundary;
            Check(boundary.ReceiptRequests == 1 && boundary.LastReceiptPath == $"/api/threads/{boundary.ThreadId}/expenses/receipt-draft" &&
                  boundary.LastReceiptAuthorization == "Bearer receipt-test" && boundary.LastReceiptField == "receiptPhoto" &&
                  boundary.LastReceiptType == "image/jpeg" && boundary.LastReceiptBytes!.SequenceEqual(Jpeg),
                "Receipt import sends the authenticated multipart photo with exact bytes to its thread endpoint");
            Check(editor.Items.Count == 1 && editor.Items[0].Name == "Jabłka" &&
                  editor.Items[0].UnitCost == 7.99m && editor.Items[0].Quantity == 0.625m &&
                  editor.Items[0].LineTotal == 4.99m && editor.Items[0].Participants.Count == 0,
                "Receipt import preserves weighted decimal quantities and leaves allocation membership for the user");
            Check(editor.SelectedCurrency?.Code == "EUR" && editor.CurrencyCode == "EUR" &&
                  editor.ExpenseDate == new DateTime(2024, 2, 29) && editor.ExpenseName == "Zakupy na kolację" &&
                  string.IsNullOrWhiteSpace(editor.Items[0].ReceiptTotalText),
                "Receipt import maps date and currency, preserves the expense name and omits redundant matching receipt totals");
            Check(boundary.Mutations == 0 && fixture.Navigation.BackCount == 0 &&
                  !editor.IsReadingReceipt && !string.IsNullOrWhiteSpace(editor.ReceiptStatusMessage),
                "Receipt analysis fills a reviewable draft without creating an expense or navigating away");
            Check(!editor.IsAddingProduct && editor.Items.All(item => !item.IsExpanded) &&
                  editor.Items[0].NeedsReview && !string.IsNullOrWhiteSpace(editor.Items[0].ParticipantsSummary),
                "Imported products start as compact summaries and flag missing participants without opening every editor");
            Check(fixture.Popups.Information.Count == 0,
                "Complete receipt imports do not show an incomplete-reading message just because participants need selection");

            editor.Items[0].UpdateParticipants([new(boundary.MemberId, "Ja")]);
            editor.Payers.Single().Amount = "4,99";
            await editor.SaveCommand.ExecuteAsync(null);
            using var body = JsonDocument.Parse(boundary.LastMutationBody!);
            var root = body.RootElement;
            var savedDate = root.GetProperty("ExpenseDate").GetDateTimeOffset();
            var expectedDate = new DateTimeOffset(new DateTime(2024, 2, 29, 0, 0, 0, DateTimeKind.Local)).ToUniversalTime();
            Check(boundary.Mutations == 1 && fixture.Navigation.BackCount == 1 &&
                  root.GetProperty("OriginalCurrencyCode").GetString() == "EUR" &&
                  savedDate.Offset == TimeSpan.Zero && savedDate == expectedDate &&
                  DateOnly.FromDateTime(savedDate.ToLocalTime().DateTime) == new DateOnly(2024, 2, 29) &&
                  root.GetProperty("Items")[0].GetProperty("Quantity").GetDecimal() == 0.625m &&
                  root.GetProperty("Items")[0].GetProperty("UnitCostOriginalCurrency").GetDecimal() == 7.99m,
                "Explicitly reviewed receipt data saves through the existing create contract with its date and currency");
        }

        using (var fixture = new Fixture())
        {
            fixture.Boundary.Draft = fixture.Boundary.Draft with
            {
                Items = [new("Niepełna pozycja", null, null, 12.50m, 0)]
            };
            var editor = await fixture.NewEditorAsync();
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            editor.ExpenseName = "Paragon do sprawdzenia";
            editor.Items[0].UpdateParticipants([new(fixture.Boundary.MemberId, "Ja")]);
            editor.Payers.Single().Amount = "12,50";
            await editor.SaveCommand.ExecuteAsync(null);
            Check(editor.Items[0].PriceText == string.Empty && editor.Items[0].QuantityText == string.Empty &&
                  !string.IsNullOrWhiteSpace(editor.Items[0].ReceiptTotalText) && fixture.Boundary.Mutations == 0 &&
                  !string.IsNullOrWhiteSpace(editor.ErrorMessage),
                "Missing OCR price and quantity remain empty and cannot silently become a valid expense");
            Check(!editor.Items[0].HasValidAmount && editor.Items[0].Total == "—" &&
                  editor.Total == "Uzupełnij kwoty" && editor.Items[0].NeedsReview && editor.Items[0].IsExpanded,
                "Incomplete OCR amounts never display a misleading zero and saving opens the row requiring correction");
            Check(fixture.Popups.Information.Count == 1,
                "Missing price or quantity triggers the receipt information box even without a server review flag");
        }

        using (var fixture = new Fixture())
        {
            fixture.Boundary.Draft = fixture.Boundary.Draft with
            {
                Items = [new("Poprawny produkt", 2.50m, 2m, 5m, 0), new("Tylko nazwa", null, null, null, 1)],
                RequiresReview = true
            };
            var editor = await fixture.NewEditorAsync();
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            Check(editor.Items.Count == 2 && editor.Items[0].Name == "Poprawny produkt" &&
                  editor.Items[0].UnitCost == 2.50m && editor.Items[0].Quantity == 2m && editor.Items[0].LineTotal == 5m &&
                  editor.Items[1].Name == "Tylko nazwa" && editor.Items[1].PriceText == string.Empty &&
                  editor.Items[1].QuantityText == string.Empty && editor.Items[1].ReceiptTotal is null &&
                  editor.Items[1].ReceiptTotalText == string.Empty && editor.Items[1].Total == "—",
                "A partial HTTP receipt preserves correct rows and name-only rows without inventing zero amounts");
            Check(fixture.Popups.Information.Count == 1 &&
                  fixture.Popups.Information[0].Title == "Paragon wymaga uzupełnienia" &&
                  fixture.Popups.Information[0].Message.Contains("ręcznie") &&
                  editor.ReceiptStatusMessage.Contains("uzupełnij") && !editor.IsReadingReceipt &&
                  string.IsNullOrWhiteSpace(editor.ErrorMessage) && fixture.Boundary.Mutations == 0,
                "A partial import displays one information box and retains a visible reminder in the editable draft");

            editor.ExpenseName = "Częściowo odczytany paragon";
            foreach (var item in editor.Items) item.UpdateParticipants([new(fixture.Boundary.MemberId, "Ja")]);
            editor.Payers.Single().Amount = "5";
            await editor.SaveCommand.ExecuteAsync(null);
            Check(fixture.Boundary.Mutations == 0 && editor.Items[1].IsExpanded &&
                  !string.IsNullOrWhiteSpace(editor.ErrorMessage),
                "Acknowledging the partial-import message cannot save a name-only item before amounts are entered");
            editor.Items[1].PriceText = "3";
            editor.Items[1].QuantityText = "1";
            editor.Payers.Single().Amount = "8";
            await editor.SaveCommand.ExecuteAsync(null);
            using var body = JsonDocument.Parse(fixture.Boundary.LastMutationBody!);
            var savedItems = body.RootElement.GetProperty("Items");
            Check(fixture.Boundary.Mutations == 1 && fixture.Navigation.BackCount == 1 &&
                  savedItems.GetArrayLength() == 2 && savedItems[0].GetProperty("Name").GetString() == "Poprawny produkt" &&
                  savedItems[0].GetProperty("UnitCostOriginalCurrency").GetDecimal() == 2.50m &&
                  savedItems[1].GetProperty("Name").GetString() == "Tylko nazwa" &&
                  savedItems[1].GetProperty("UnitCostOriginalCurrency").GetDecimal() == 3m &&
                  savedItems[1].GetProperty("Quantity").GetDecimal() == 1m,
                "Manually completed receipt rows save through the normal expense contract alongside correctly recognized rows");
        }

        using (var fixture = new Fixture())
        {
            fixture.Boundary.Draft = fixture.Boundary.Draft with { RequiresReview = true };
            var editor = await fixture.NewEditorAsync();
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            Check(editor.Items.Single().HasValidAmount && fixture.Popups.Information.Count == 1 &&
                  editor.ReceiptStatusMessage.Contains("brakujące") && fixture.Boundary.Mutations == 0,
                "A server review flag warns about omitted products even when every returned row has complete amounts");
        }

        using (var fixture = new Fixture())
        {
            fixture.Boundary.Draft = fixture.Boundary.Draft with
            {
                Items = [new("Ser żółty", 11.90m, 0.5m, 5.95m, 0), new("Gruszki", 7.50m, 2m, 15m, 1)]
            };
            var editor = await fixture.NewEditorAsync();
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            var first = editor.Items[0];
            var second = editor.Items[1];
            var collapsedText = first.ToggleDetailsText;
            editor.ToggleProductDetailsCommand.Execute(first);
            Check(first.IsExpanded && !second.IsExpanded && first.ToggleDetailsText != collapsedText,
                "Opening a compact product exposes its editor and updates the collapse action");
            editor.ToggleProductDetailsCommand.Execute(second);
            Check(!first.IsExpanded && second.IsExpanded,
                "Opening another product closes the previous editor to keep the receipt list compact");
            editor.ToggleProductDetailsCommand.Execute(second);
            Check(editor.Items.All(item => !item.IsExpanded),
                "The active product editor can be collapsed back into its summary");

            first.UpdateParticipants([new(fixture.Boundary.MemberId, "Ja")]);
            var changed = new HashSet<string?>();
            first.PropertyChanged += (_, args) => changed.Add(args.PropertyName);
            var originalAmountSummary = first.AmountSummary;
            first.PriceText = "12";
            Check(first.HasValidAmount && first.NeedsReview && !string.IsNullOrWhiteSpace(first.ReviewText) &&
                  first.AmountSummary != originalAmountSummary && first.Total == ExpenseAmount.Format(6m, "EUR") &&
                  editor.Total == ExpenseAmount.Format(21m, "EUR") &&
                  changed.Contains(nameof(ExpenseDraftItemViewModel.AmountSummary)) &&
                  changed.Contains(nameof(ExpenseDraftItemViewModel.NeedsReview)) &&
                  changed.Contains(nameof(ExpenseDraftItemViewModel.ReviewText)),
                "Editing a price updates compact summaries and the receipt discrepancy warning through binding notifications");
            first.PriceText = "11,90";
            Check(!first.NeedsReview && string.IsNullOrWhiteSpace(first.ReviewText) &&
                  editor.Total == ExpenseAmount.Format(20.95m, "EUR"),
                "Correcting the amount clears its receipt warning while restoring the calculated total");
            first.Name = " ";
            Check(first.NeedsReview && !string.IsNullOrWhiteSpace(first.ReviewText),
                "A collapsed product with a missing name still advertises that it needs review");
            first.Name = "Ser żółty";
            first.QuantityText = string.Empty;
            Check(!first.HasValidAmount && first.Total == "—" && editor.Total == "Uzupełnij kwoty",
                "Clearing quantity invalidates both row and overall totals immediately");
            first.QuantityText = "0,5";
            Check(first.HasValidAmount && !first.NeedsReview && editor.Total == ExpenseAmount.Format(20.95m, "EUR"),
                "Re-entering a valid weighted quantity restores the compact total without reopening the row");

            editor.ToggleProductDetailsCommand.Execute(first);
            editor.ToggleAddProductCommand.Execute(null);
            Check(editor.IsAddingProduct && editor.Items.All(item => !item.IsExpanded),
                "The manual product form opens on demand and closes expanded receipt rows");
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            Check(!editor.IsAddingProduct && !editor.IsParticipantEditorOpen &&
                  editor.Items.All(item => !item.IsExpanded) && editor.Total == ExpenseAmount.Format(20.95m, "EUR"),
                "Replacing a receipt resets editors to the compact list and recalculates the new draft");
        }

        foreach (var (price, quantity) in new (string Price, string Quantity)[]
                 {
                     ("0", "1"), ("-1", "1"), ("bad", "1"), ("1", "0"), ("1", "-1"),
                     ("1.001", "1"), ("1", "0.00001"), ("1000000000000000", "1"),
                     ("1", "10000000000"), ("999999999999999.99", "9999999999.9999"),
                     ("79228162514264337593543950335", "2")
                 })
        {
            var item = new ExpenseDraftItemViewModel
            {
                Name = "Do poprawy", CurrencyCode = "PLN", CurrencyPrecision = 2,
                PriceText = price, QuantityText = quantity
            };
            item.UpdateParticipants([new(Guid.NewGuid(), "Ja")]);
            Check(!item.HasValidAmount && item.NeedsReview && item.Total == "—",
                $"Invalid or out-of-range amounts ({price} × {quantity}) remain visibly incomplete in a compact row");
        }

        using (var fixture = new Fixture())
        {
            fixture.Boundary.IncludeSecondMember = true;
            fixture.Boundary.Draft = fixture.Boundary.Draft with
            {
                Items = [new("Ser żółty", 11.90m, 0.5m, 5.95m, 0), new("Gruszki", 7.50m, 2m, 15m, 1)]
            };
            var editor = await fixture.NewEditorAsync();
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            var first = editor.Items[0];
            var second = editor.Items[1];
            first.UpdateParticipants([new(fixture.Boundary.MemberId, "Ja")]);
            second.UpdateParticipants([new(fixture.Boundary.OtherMemberId, "Druga osoba")]);

            editor.EditAllParticipantsCommand.Execute(null);
            Check(editor.IsParticipantEditorOpen && !string.IsNullOrWhiteSpace(editor.ParticipantEditorTitle),
                "Bulk participant selection opens a named editor for the receipt products");
            SelectParticipants(editor, fixture.Boundary.MemberId, fixture.Boundary.OtherMemberId);
            editor.CloseParticipantsCommand.Execute(null);
            Check(!editor.IsParticipantEditorOpen && first.Participants.Single().Id == fixture.Boundary.MemberId &&
                  second.Participants.Single().Id == fixture.Boundary.OtherMemberId,
                "Canceling bulk participant choices preserves each product's existing allocations");

            editor.EditAllParticipantsCommand.Execute(null);
            SelectParticipants(editor, fixture.Boundary.OtherMemberId);
            await editor.SaveParticipantsCommand.ExecuteAsync(null);
            Check(!editor.IsParticipantEditorOpen && editor.Items.All(item =>
                      item.Participants.Single().Id == fixture.Boundary.OtherMemberId && !item.NeedsReview) &&
                  first.ParticipantsSummary.Contains("Druga osoba"),
                "Saving explicit bulk choices applies the same selected memberships and refreshed summaries to all products");

            editor.EditParticipantsCommand.Execute(first);
            SelectParticipants(editor, fixture.Boundary.MemberId);
            await editor.SaveParticipantsCommand.ExecuteAsync(null);
            Check(first.Participants.Single().Id == fixture.Boundary.MemberId &&
                  second.Participants.Single().Id == fixture.Boundary.OtherMemberId,
                "Per-product allocation editing remains independent after applying participants in bulk");

            first.PriceText = string.Empty;
            editor.ToggleProductDetailsCommand.Execute(second);
            editor.ExpenseName = "Paragon do sprawdzenia";
            await editor.SaveCommand.ExecuteAsync(null);
            Check(first.IsExpanded && !second.IsExpanded && fixture.Boundary.Mutations == 0,
                "Saving a draft expands only the first invalid product instead of leaving its problem hidden");
        }

        using (var fixture = new Fixture())
        {
            fixture.Boundary.Draft = fixture.Boundary.Draft with
            {
                Items = [new("Niezgodna suma", 7.99m, 0.625m, 8m, 0), new("Rabat", -1m, 1m, -1m, 1)]
            };
            var editor = await fixture.NewEditorAsync();
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            Check(editor.Items.Count == 2 && !string.IsNullOrWhiteSpace(editor.Items[0].ReceiptWarning) &&
                  editor.Items[1].UnitCost == -1m && !string.IsNullOrWhiteSpace(editor.Items[1].ReceiptTotalText),
                "Receipt discrepancies and discounts remain visible instead of being dropped or normalized into positive costs");
        }

        foreach (var code in new string?[] { null, "UNKNOWN" })
        {
            using var fixture = new Fixture();
            fixture.Boundary.Draft = fixture.Boundary.Draft with { OriginalCurrencyCode = code, ExpenseDate = null };
            var editor = await fixture.NewEditorAsync();
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            editor.ExpenseName = "Brakujące dane";
            editor.Items[0].UpdateParticipants([new(fixture.Boundary.MemberId, "Ja")]);
            editor.Payers.Single().Amount = "4,99";
            await editor.SaveCommand.ExecuteAsync(null);
            Check(editor.SelectedCurrency is null && editor.ExpenseDate is null && fixture.Boundary.Mutations == 0,
                $"Missing OCR date and {(code is null ? "missing" : "unknown")} currency require explicit correction before saving");
        }

        using (var fixture = new Fixture())
        {
            var editor = await fixture.NewEditorAsync();
            await SeedManualFieldsAsync(editor);
            fixture.Popups.ConfirmResult = false;
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            Check(HasManualFields(editor) && fixture.Popups.ConfirmCount == 1 && fixture.Boundary.Mutations == 0,
                "Declining receipt replacement preserves products, unfinished product input, payments and the expense name");
        }

        foreach (var currency in new[] { "PLN", "EUR" })
        {
            using var fixture = new Fixture();
            fixture.Boundary.Draft = fixture.Boundary.Draft with { OriginalCurrencyCode = currency };
            var editor = await fixture.NewEditorAsync();
            await SeedManualFieldsAsync(editor);
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            Check(fixture.Popups.ConfirmCount == 1 && editor.Items.Single().Name == "Jabłka" &&
                  editor.ProductName == string.Empty && editor.ProductPrice == string.Empty &&
                  editor.Payers.Single().Amount == (currency == "PLN" ? "12" : string.Empty),
                $"Confirmed receipt replacement {(currency == "PLN" ? "retains same-currency payments" : "clears payments when currency changes")}");
        }

        foreach (var status in new[] { HttpStatusCode.Forbidden, HttpStatusCode.UnprocessableEntity, HttpStatusCode.BadGateway })
        {
            using var fixture = new Fixture();
            fixture.Boundary.ReceiptStatus = status;
            var editor = await fixture.NewEditorAsync();
            await SeedManualFieldsAsync(editor);
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            Check(HasManualFields(editor) && !editor.IsReadingReceipt &&
                  !string.IsNullOrWhiteSpace(editor.ErrorMessage) && fixture.Boundary.Mutations == 0 &&
                  fixture.Popups.Information.Count == 0,
                $"Receipt HTTP {(int)status} leaves the manual draft intact and displays an actionable error");
        }

        using (var fixture = new Fixture())
        {
            fixture.Boundary.Draft = fixture.Boundary.Draft with { ThreadId = Guid.NewGuid() };
            var editor = await fixture.NewEditorAsync();
            await SeedManualFieldsAsync(editor);
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            Check(HasManualFields(editor) && !string.IsNullOrWhiteSpace(editor.ErrorMessage) &&
                  fixture.Boundary.Mutations == 0,
                "A receipt response for another thread cannot replace the active draft");
        }

        using (var fixture = new Fixture())
        {
            fixture.Picker.Photo = null;
            var editor = await fixture.NewEditorAsync();
            await SeedManualFieldsAsync(editor);
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            Check(HasManualFields(editor) && fixture.Boundary.ReceiptRequests == 0 && !editor.IsReadingReceipt,
                "Canceling the native photo picker does not send OCR or overwrite form fields");
        }

        using (var fixture = new Fixture())
        {
            fixture.Boundary.PauseReceiptResponse = true;
            fixture.Boundary.Draft = fixture.Boundary.Draft with { RequiresReview = true };
            var editor = await fixture.NewEditorAsync();
            await SeedManualFieldsAsync(editor);
            var import = editor.ImportReceiptCommand.ExecuteAsync(null);
            await fixture.Boundary.ReceiptEntered.Task.WaitAsync(TimeSpan.FromSeconds(10));
            await editor.SaveCommand.ExecuteAsync(null);
            Check(editor.IsReadingReceipt && !editor.CanImportReceipt && !editor.IsEditorSurfaceEnabled &&
                  fixture.Boundary.Mutations == 0,
                "In-flight receipt analysis blocks duplicate import, form editing and save");
            editor.ImportReceiptCancelCommand.Execute(null);
            fixture.Boundary.ReleaseReceipt.TrySetResult();
            await import.WaitAsync(TimeSpan.FromSeconds(10));
            Check(HasManualFields(editor) && !editor.IsReadingReceipt && fixture.Boundary.ReceiptToken.IsCancellationRequested &&
                  fixture.Boundary.Mutations == 0 && fixture.Popups.Information.Count == 0,
                "Canceling OCR propagates cancellation and discards a late successful response without replacing the draft");
        }

        using (var fixture = new Fixture())
        {
            var editor = await fixture.NewEditorAsync(editing: true);
            await editor.ImportReceiptCommand.ExecuteAsync(null);
            Check(editor.IsEditing && !editor.IsCreating && !editor.CanImportReceipt &&
                  fixture.Picker.Calls == 0 && fixture.Boundary.ReceiptRequests == 0,
                "Receipt import cannot overwrite an existing expense through the editing form");
        }

        using (var fixture = new Fixture())
        {
            var api = fixture.Provider.GetRequiredService<IExpensesApiClient>();
            var result = await api.ParseReceiptAsync(fixture.Boundary.ThreadId, Png, "image/png");
            Check(result.IsSuccess && fixture.Boundary.LastReceiptBytes!.SequenceEqual(Png) &&
                  fixture.Boundary.LastReceiptType == "image/png" && fixture.Boundary.LastReceiptFileName!.EndsWith(".png"),
                "The API client keeps PNG binary data and its multipart content type and extension");
            var before = fixture.Boundary.ReceiptRequests;
            var invalid = new[]
            {
                new ParseExpenseReceiptCommand(fixture.Boundary.ThreadId, [], "image/jpeg"),
                new ParseExpenseReceiptCommand(fixture.Boundary.ThreadId, new byte[ParseExpenseReceiptCommand.MaxReceiptPhotoBytes + 1], "image/jpeg"),
                new ParseExpenseReceiptCommand(fixture.Boundary.ThreadId, Jpeg, "application/pdf")
            };
            foreach (var request in invalid)
            {
                var rejected = await fixture.Mediator.Send(request);
                Check(!rejected.IsSuccess && fixture.Boundary.ReceiptRequests == before,
                    $"Invalid receipt input ({request.ReceiptPhoto.Length} bytes, {request.ContentType}) is rejected before HTTP");
            }
        }

        return passed;
    }

    private static void SelectParticipants(ExpenseEditorViewModel editor, params Guid[] memberIds)
    {
        var choices = editor.AddedParticipants.Concat(editor.AvailableParticipants).ToList();
        foreach (var choice in choices)
        {
            if (choice.IsSelected != memberIds.Contains(choice.Id))
                editor.ToggleParticipantCommand.Execute(choice);
        }
    }

    private static async Task SeedManualFieldsAsync(ExpenseEditorViewModel editor)
    {
        editor.ExpenseName = "Wpisane ręcznie";
        editor.ProductName = "Ręczny produkt";
        editor.ProductPrice = "12";
        editor.ProductQuantity = "1";
        await editor.AddProductCommand.ExecuteAsync(null);
        editor.ProductName = "Jeszcze nie dodano";
        editor.ProductPrice = "3,50";
        editor.ProductQuantity = "2";
        editor.Payers.Single().Amount = "12";
        editor.ExpenseDate = new DateTime(2026, 10, 20);
    }

    private static bool HasManualFields(ExpenseEditorViewModel editor)
        => editor.Items.Count == 1 && editor.Items[0].Name == "Ręczny produkt" &&
           editor.Items[0].UnitCost == 12m && editor.Items[0].Quantity == 1m &&
           editor.ProductName == "Jeszcze nie dodano" && editor.ProductPrice == "3,50" && editor.ProductQuantity == "2" &&
           editor.ExpenseName == "Wpisane ręcznie" && editor.Payers.Single().Amount == "12" &&
           editor.CurrencyCode == "PLN" && editor.ExpenseDate == new DateTime(2026, 10, 20);

    private sealed class Fixture : IDisposable
    {
        public ReceiptBoundary Boundary { get; } = new();
        public ReceiptPicker Picker { get; } = new();
        public ReceiptPopups Popups { get; } = new();
        public ReceiptNavigation Navigation { get; } = new();
        public ServiceProvider Provider { get; }
        public IMediator Mediator => Provider.GetRequiredService<IMediator>();
        private ReceiptSession Session { get; }

        public Fixture()
        {
            Session = new(Boundary.UserId);
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<ISecureStorageService>(Session);
            services.AddApiClients("localhost");
            services.AddApplication();
            services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => Boundary));
            Provider = services.BuildServiceProvider();
        }

        public async Task<ExpenseEditorViewModel> NewEditorAsync(bool editing = false)
        {
            var editor = new ExpenseEditorViewModel(Mediator, Session, Navigation, Popups, Picker);
            await editor.Initialize(new ExpenseNavigationParameter(new ThreadNavigationParameter(Boundary.ThreadId, "Test", false),
                editing ? Boundary.ExpenseId : null));
            if (!editor.IsFormReady) throw new InvalidOperationException($"Receipt fixture initialization failed: {editor.ErrorMessage}");
            return editor;
        }

        public void Dispose() => Provider.Dispose();
    }

    private sealed class ReceiptBoundary : HttpMessageHandler
    {
        public Guid ThreadId { get; } = Guid.NewGuid();
        public Guid UserId { get; } = Guid.NewGuid();
        public Guid MemberId { get; } = Guid.NewGuid();
        public Guid OtherMemberId { get; } = Guid.NewGuid();
        public bool IncludeSecondMember { get; set; }
        public Guid ExpenseId { get; } = Guid.NewGuid();
        public ExpenseReceiptDraftResponseDto Draft { get; set; }
        public HttpStatusCode ReceiptStatus { get; set; } = HttpStatusCode.OK;
        public int ReceiptRequests { get; private set; }
        public int Mutations { get; private set; }
        public string? LastReceiptPath { get; private set; }
        public string? LastReceiptAuthorization { get; private set; }
        public string? LastReceiptField { get; private set; }
        public string? LastReceiptFileName { get; private set; }
        public string? LastReceiptType { get; private set; }
        public byte[]? LastReceiptBytes { get; private set; }
        public string? LastMutationBody { get; private set; }
        public bool PauseReceiptResponse { get; set; }
        public CancellationToken ReceiptToken { get; private set; }
        public TaskCompletionSource ReceiptEntered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource ReleaseReceipt { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public ReceiptBoundary() => Draft = new(ThreadId, null, "EUR", new DateOnly(2024, 2, 29),
            [new("Jabłka", 7.99m, 0.625m, 4.99m, 0)]);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path.EndsWith("/receipt-draft"))
            {
                ReceiptRequests++;
                LastReceiptPath = path;
                LastReceiptAuthorization = request.Headers.Authorization?.ToString();
                if (request.Method != HttpMethod.Post || request.Content is not MultipartFormDataContent multipart)
                    throw new InvalidOperationException("Receipt analysis must be a multipart POST.");
                var file = multipart.Single();
                LastReceiptField = file.Headers.ContentDisposition?.Name?.Trim('"');
                LastReceiptFileName = file.Headers.ContentDisposition?.FileName?.Trim('"');
                LastReceiptType = file.Headers.ContentType?.MediaType;
                LastReceiptBytes = await file.ReadAsByteArrayAsync(ct);
                ReceiptToken = ct;
                ReceiptEntered.TrySetResult();
                // Deliberately ignore cancellation here to emulate a late server response.
                if (PauseReceiptResponse) await ReleaseReceipt.Task;
                return ReceiptStatus == HttpStatusCode.OK
                    ? Json(Draft)
                    : Json(new { status = (int)ReceiptStatus, detail = "Nie udało się odczytać paragonu. Spróbuj ponownie." }, ReceiptStatus);
            }
            if (path.EndsWith("/currencies"))
                return Json(new[]
                {
                    new { Id = 1, Code = "PLN", Name = "Polski złoty", Symbol = "zł", Precision = 2 },
                    new { Id = 2, Code = "EUR", Name = "Euro", Symbol = "€", Precision = 2 }
                });
            if (path == $"/api/threads/{ThreadId}")
            {
                List<ThreadMemberResponseDto> members = [new(MemberId, "Ja", UserId, new(1, "Admin"), ThreadId)];
                if (IncludeSecondMember)
                    members.Add(new(OtherMemberId, "Druga osoba", Guid.NewGuid(), new(2, "Member"), ThreadId));
                return Json(new ThreadDetailsResponseDto(ThreadId, "Test", "PLN", new(1, "GROUP", "Group"),
                    DateTimeOffset.UtcNow, members));
            }
            if (path == $"/api/threads/{ThreadId}/expenses/{ExpenseId}" && request.Method == HttpMethod.Get)
                return Json(Expense());
            if (path == $"/api/threads/{ThreadId}/expenses" && request.Method == HttpMethod.Post)
            {
                Mutations++;
                LastMutationBody = await request.Content!.ReadAsStringAsync(ct);
                return Json(Expense());
            }
            throw new InvalidOperationException($"Unexpected receipt-check HTTP request: {request.Method} {path}");
        }

        private ExpenseDetailsResponseDto Expense() => new(ExpenseId, MemberId, ThreadId, "Wydatek", "PLN", "PLN",
            10m, 10m, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow,
            [new(Guid.NewGuid(), ExpenseId, 0, "Produkt", 10m, 1m, 10m, 10m, new(1, "Equal"), [])],
            [new(ExpenseId, MemberId, 10m, 10m)]);

        private static HttpResponseMessage Json(object response, HttpStatusCode status = HttpStatusCode.OK)
            => new(status) { Content = new StringContent(JsonSerializer.Serialize(response), Encoding.UTF8, "application/json") };
    }

    private sealed class ReceiptPicker : IReceiptPhotoPicker
    {
        public ReceiptPhoto? Photo { get; set; } = new(Jpeg, "image/jpeg");
        public int Calls { get; private set; }
        public Task<ReceiptPhoto?> PickAsync(CancellationToken ct = default)
        {
            Calls++;
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(Photo);
        }
    }

    private sealed class ReceiptSession(Guid userId) : ISecureStorageService
    {
        public Task<Guid?> GetUserIdAsync() => Task.FromResult<Guid?>(userId);
        public Task<string?> GetAccessTokenAsync() => Task.FromResult<string?>("receipt-test");
        public Task SaveAuthSessionAsync(AuthResponse response) => Task.CompletedTask;
        public Task<Guid> GetOrCreateDeviceId() => Task.FromResult(Guid.Empty);
        public Task<Guid?> GetDeviceId() => Task.FromResult<Guid?>(Guid.Empty);
        public Task<string?> GetRefreshTokenAsync() => Task.FromResult<string?>(null);
        public Task<DateTimeOffset?> GetAccessTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
        public Task<DateTimeOffset?> GetRefreshTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
        public Task<Guid?> GetSessionIdAsync() => Task.FromResult<Guid?>(null);
        public Task ClearAuthSessionAsync() => Task.CompletedTask;
    }

    private sealed class ReceiptNavigation : INavigationService
    {
        public int BackCount { get; private set; }
        public Task GoToAsync<TViewModel>() where TViewModel : class => Task.CompletedTask;
        public Task GoToAsync<TViewModel, TParameter>(TParameter parameter) where TViewModel : class => Task.CompletedTask;
        public Task GoToAndClearStackAsync<TViewModel>() where TViewModel : class => Task.CompletedTask;
        public Task GoBackAsync() { BackCount++; return Task.CompletedTask; }
    }

    private sealed class ReceiptPopups : IPopupService
    {
        public bool ConfirmResult { get; set; } = true;
        public int ConfirmCount { get; private set; }
        public List<(string Title, string Message)> Information { get; } = [];
        public Task<TResult?> ShowAsync<TPopupViewModel, TParameter, TResult>(TParameter parameter) where TPopupViewModel : class
            => Task.FromResult(default(TResult));
        public Task ShowInfoAsync(string title, string message, string buttonText = "OK")
        {
            Information.Add((title, message));
            return Task.CompletedTask;
        }
        public Task ShowErrorAsync(string title, string message, string buttonText = "OK") => Task.CompletedTask;
        public Task<bool> ShowConfirmAsync(string title, string message, string accept = "OK", string cancel = "Anuluj")
        {
            ConfirmCount++;
            return Task.FromResult(ConfirmResult);
        }
    }
}

internal sealed class NullReceiptPhotoPicker : IReceiptPhotoPicker
{
    public Task<ReceiptPhoto?> PickAsync(CancellationToken ct = default) => Task.FromResult<ReceiptPhoto?>(null);
}
