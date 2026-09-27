using System.Net;
using System.Text;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Expenses.Requests;
using PiggyApp.Frontend.Contracts.Expenses.Responses;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;
using PiggyApp.Identity.API.Client.Extensions;

internal static class ExpenseChecks
{
    public static async Task<int> RunAsync()
    {
        var passed = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException(name);
            Console.WriteLine($"PASS {name}");
            passed++;
        }

        Check(ExpenseAmount.TryParse("12,50", out var comma) && comma == 12.50m &&
              ExpenseAmount.TryParse("12.50", out var dot) && dot == 12.50m,
            "Expense input accepts Polish and invariant decimal separators without binary floating point");
        Check(!ExpenseAmount.TryParse("1,2,3", out _) && !ExpenseAmount.TryParse("NaN", out _) &&
              !ExpenseAmount.TryParse("999999999999999999999999999999999", out _),
            "Malformed, non-finite and overflowing expense input is rejected");
        var roundDown = new ExpenseDraftItemViewModel { PriceText = "0.05", QuantityText = "0.5", CurrencyPrecision = 2 };
        var roundUp = new ExpenseDraftItemViewModel { PriceText = "0.15", QuantityText = "0.5", CurrencyPrecision = 2 };
        Check(roundDown.LineTotal == 0.02m && roundUp.LineTotal == 0.08m,
            "Expense line rounding matches backend midpoint-to-even in both directions");
        var wholeCurrency = new ExpenseDraftItemViewModel { PriceText = "1", QuantityText = "2.5", CurrencyPrecision = 0 };
        Check(wholeCurrency.LineTotal == 2m, "Zero-decimal currencies use catalog precision rather than forced cents");

        var boundary = new ExpenseBoundary();
        var session = new ExpenseSession { UserId = boundary.UserId };
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ISecureStorageService>(session);
        services.AddApiClients("localhost");
        services.AddApplication();
        services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => boundary));
        using var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();
        var popups = new ExpensePopupService();
        var navigation = new ExpenseNavigationService();
        var thread = new ThreadNavigationParameter(boundary.ThreadId, "Testowy rachunek", false);
        ExpenseEditorViewModel Editor() => new(mediator, session, navigation, popups);

        var newExpense = Editor();
        await newExpense.Initialize(new(thread));
        newExpense.ExpenseName = "Nowy wydatek";
        newExpense.ProductName = "Produkt";
        newExpense.ProductPrice = "12,50";
        newExpense.ProductQuantity = "2";
        await newExpense.AddProductCommand.ExecuteAsync(null);
        await newExpense.SaveCommand.ExecuteAsync(null);
        Check(newExpense.IsFormReady && newExpense.Items.Count == 1 && newExpense.CanSave &&
              boundary.Mutations == 0 && newExpense.ErrorMessage.Contains("Suma wpłat"),
            "New expense requires payments matching its products before sending POST");
        newExpense.IsParticipantEditorOpen = true;
        var editorBlocked = !newExpense.IsEditorSurfaceEnabled;
        newExpense.IsParticipantEditorOpen = false;
        Check(editorBlocked && newExpense.IsEditorSurfaceEnabled,
            "Participant modal disables the underlying editor until the modal closes");

        boundary.PayerId = boundary.OtherMemberId;
        var forbidden = Editor();
        await forbidden.Initialize(new(thread, boundary.ExpenseId));
        await forbidden.SaveCommand.ExecuteAsync(null);
        Check(!forbidden.CanSave && boundary.Mutations == 0,
            "Non-payer cannot rewrite an expense through the edit viewmodel");

        boundary.PayerId = boundary.MyMemberId;
        var editable = Editor();
        await editable.Initialize(new(thread, boundary.ExpenseId));
        Check(editable.CanSave && editable.Items.Count == 1 && editable.Payers.Count == 3,
            "Existing payer can edit a fully represented equal-split expense");
        editable.Items[0].PriceText = "20";
        await editable.SaveCommand.ExecuteAsync(null);
        Check(boundary.Mutations == 0 && editable.ErrorMessage.Contains("Suma wpłat"),
            "Changing products cannot persist mismatched payer and product totals");

        var participants = editable.Items[0].Participants.ToList();
        editable.Items[0].UpdateParticipants([]);
        await editable.SaveCommand.ExecuteAsync(null);
        Check(boundary.Mutations == 0 && editable.ErrorMessage.Contains("produkty"),
            "An expense item with no allocation participants cannot be sent");
        editable.Items[0].UpdateParticipants(participants);
        editable.Items[0].PriceText = "20.001";
        await editable.SaveCommand.ExecuteAsync(null);
        Check(boundary.Mutations == 0 && editable.ErrorMessage.Contains("precyzji"),
            "Currency-specific price precision is checked before PATCH");
        editable.Items[0].PriceText = "20";
        editable.Items[0].QuantityText = "1.00001";
        await editable.SaveCommand.ExecuteAsync(null);
        Check(boundary.Mutations == 0, "Quantity exceeding the backend four-decimal scale cannot be sent");
        editable.Items[0].QuantityText = "1";
        editable.Payers.Single(payer => payer.Id == boundary.MyMemberId).Amount = "20";
        await editable.SaveCommand.ExecuteAsync(null);
        Check(boundary.Mutations == 1 && navigation.BackCount == 1,
            "Valid edit persists once and returns only after API success");
        using (var payload = JsonDocument.Parse(boundary.LastBody!))
        {
            var item = payload.RootElement.GetProperty("Items")[0];
            Check(item.GetProperty("Position").GetInt32() == 0 &&
                  item.GetProperty("SplitTypeId").GetInt32() == 1 &&
                  item.GetProperty("AllocationThreadMemberIds").GetArrayLength() == 2 &&
                  payload.RootElement.GetProperty("Payers")[0].GetProperty("ThreadMemberId").GetGuid() == boundary.MyMemberId,
                "Viewmodel PATCH preserves member identities, equal allocations and ordered item replacement");
        }

        boundary.SplitType = 3;
        var unsupported = Editor();
        await unsupported.Initialize(new(thread, boundary.ExpenseId));
        await unsupported.SaveCommand.ExecuteAsync(null);
        Check(!unsupported.CanSave && boundary.Mutations == 1,
            "Unsupported historic split is never silently converted to equal splitting");
        boundary.SplitType = 1;
        boundary.HasUnknownAllocation = true;
        var historical = Editor();
        await historical.Initialize(new(thread, boundary.ExpenseId));
        await historical.SaveCommand.ExecuteAsync(null);
        Check(!historical.CanSave && boundary.Mutations == 1,
            "Missing historic membership blocks destructive loss of its existing allocations");
        boundary.HasUnknownAllocation = false;

        session.UserId = null;
        boundary.PayerId = boundary.PlaceholderMemberId;
        var signedOut = Editor();
        await signedOut.Initialize(new(thread, boundary.ExpenseId));
        await signedOut.SaveCommand.ExecuteAsync(null);
        Check(!signedOut.CanSave && boundary.Mutations == 1,
            "Missing session does not match a placeholder member whose ProfileId is also null");
        var signedOutCreate = Editor();
        await signedOutCreate.Initialize(new(thread));
        await signedOutCreate.SaveCommand.ExecuteAsync(null);
        Check(!signedOutCreate.CanSave && boundary.Mutations == 1,
            "Missing session cannot create an expense using a placeholder membership");

        session.UserId = boundary.UserId;
        boundary.PayerId = boundary.MyMemberId;
        var detail = new ExpenseDetailViewModel(mediator, session, navigation);
        await detail.Initialize(new(thread, boundary.ExpenseId));
        var detailReadCount = boundary.ExpenseReads;
        await detail.Initialize(new(thread, boundary.ExpenseId));
        Check(detail.HasLoaded && detail.CanEdit && boundary.ExpenseReads == detailReadCount,
            "Repeated navigation parameter delivery does not load the same expense twice");
        boundary.DenyExpenseReads = true;
        await detail.RefreshAsync();
        Check(!detail.HasLoaded && !detail.CanEdit && detail.Items.Count == 0 &&
              string.IsNullOrEmpty(detail.ExpenseName) && !string.IsNullOrEmpty(detail.ErrorMessage),
            "Failed detail refresh clears stale financial data and edit authorization");
        boundary.DenyExpenseReads = false;
        var settlement = new SettlementViewModel(mediator, session, navigation, popups);
        await settlement.Initialize(thread);
        settlement.Amount = "10";
        settlement.ToMember = settlement.FromMember;
        await settlement.SaveCommand.ExecuteAsync(null);
        Check(boundary.Mutations == 1, "Settlement cannot send money from and to the same member");
        settlement.ToMember = settlement.Members.Single(member => member.Id == boundary.OtherMemberId);
        await settlement.SaveCommand.ExecuteAsync(null);
        using (var payload = JsonDocument.Parse(boundary.LastBody!))
        {
            Check(boundary.Mutations == 2 &&
                  payload.RootElement.GetProperty("RecordedByThreadMemberId").GetGuid() == boundary.MyMemberId &&
                  payload.RootElement.GetProperty("FromThreadMemberId").GetGuid() == boundary.MyMemberId &&
                  payload.RootElement.GetProperty("ToThreadMemberId").GetGuid() == boundary.OtherMemberId,
                "Settlement records the actual payer, recipient and authenticated recorder membership");
        }

        var list = new ExpenseListViewModel(mediator, navigation);
        await list.Initialize(thread);
        Check(list.IsEmpty, "The expense list initially reflects the server response");
        newExpense.Payers.Single(payer => payer.Id == boundary.MyMemberId).Amount = "15";
        newExpense.Payers.Single(payer => payer.Id == boundary.OtherMemberId).Amount = "10";
        newExpense.Items[0].UpdateParticipants(newExpense.Items[0].Participants.Take(2));
        await newExpense.Initialize(new(thread));
        Check(newExpense.Items.Count == 1 && newExpense.Payers[0].Amount == "15",
            "Repeated navigation parameters preserve an unsaved new expense");

        var beforeCreate = boundary.Mutations;
        var beforeNavigation = navigation.BackCount;
        boundary.RejectMutations = true;
        await newExpense.SaveCommand.ExecuteAsync(null);
        Check(boundary.Mutations == beforeCreate + 1 && boundary.CreatedExpense is null &&
              navigation.BackCount == beforeNavigation && newExpense.CanSave &&
              newExpense.Items.Count == 1 && !string.IsNullOrWhiteSpace(newExpense.ErrorMessage),
            "Failed POST preserves the editor and payments without navigating away");
        boundary.RejectMutations = false;
        await newExpense.SaveCommand.ExecuteAsync(null);
        Check(boundary.Mutations == beforeCreate + 2 && boundary.CreatedExpense is not null &&
              boundary.LastMethod == HttpMethod.Post && navigation.BackCount == beforeNavigation + 1,
            "Valid new expense sends one atomic POST and returns after success");
        using (var payload = JsonDocument.Parse(boundary.LastBody!))
        {
            var root = payload.RootElement;
            var item = root.GetProperty("Items")[0];
            Check(root.GetProperty("CreatedByThreadMemberId").GetGuid() == boundary.MyMemberId &&
                  root.GetProperty("OriginalCurrencyCode").GetString() == "PLN" &&
                  root.GetProperty("ExpenseDate").GetDateTimeOffset().Offset == TimeSpan.Zero &&
                  root.GetProperty("Name").GetString() == "Nowy wydatek" &&
                  root.GetProperty("Payers").GetArrayLength() == 2 &&
                  root.GetProperty("Payers")[0].GetProperty("AmountPaidOriginalCurrency").GetDecimal() == 15m &&
                  item.GetProperty("UnitCostOriginalCurrency").GetDecimal() == 12.50m &&
                  item.GetProperty("Quantity").GetDecimal() == 2m &&
                  item.GetProperty("Position").GetInt32() == 0 &&
                  item.GetProperty("SplitTypeId").GetInt32() == 1 &&
                  item.GetProperty("AllocationThreadMemberIds").GetArrayLength() == 2,
                "POST includes authenticated creator, UTC date, currency, decimal amounts, payers and allocations");
        }
        await newExpense.SaveCommand.ExecuteAsync(null);
        Check(boundary.Mutations == beforeCreate + 2,
            "A completed save cannot create a duplicate expense");
        await list.RefreshAsync();
        var createdId = boundary.CreatedExpense!.Id;
        Check(list.Expenses.Single().Id == createdId && list.Expenses[0].Name == "Nowy wydatek" &&
              list.Expenses[0].Total == ExpenseAmount.Format(25m, "PLN"),
            "Refreshing the list displays the newly persisted expense and its real total");

        var createdParameter = new ExpenseNavigationParameter(thread, createdId);
        await detail.Initialize(createdParameter);
        var editCreated = Editor();
        await editCreated.Initialize(createdParameter);
        Check(detail.CanEdit && editCreated.CanSave && editCreated.Items.Count == 1 &&
              editCreated.Items[0].Participants.Count == 2 &&
              editCreated.Payers.Single(payer => payer.Id == boundary.MyMemberId).Amount == "15",
            "A newly created expense reloads with editable payments and allocation membership");
        editCreated.ExpenseName = "Poprawiony wydatek";
        editCreated.Items[0].PriceText = "20";
        editCreated.Payers.Single(payer => payer.Id == boundary.MyMemberId).Amount = "30";
        boundary.RejectMutations = true;
        var beforeEditNavigation = navigation.BackCount;
        await editCreated.SaveCommand.ExecuteAsync(null);
        Check(navigation.BackCount == beforeEditNavigation && editCreated.CanSave &&
              boundary.CreatedExpense.Name == "Nowy wydatek" && !string.IsNullOrWhiteSpace(editCreated.ErrorMessage),
            "Failed PATCH leaves persisted values intact and preserves the edited draft for retry");
        boundary.RejectMutations = false;
        await editCreated.SaveCommand.ExecuteAsync(null);
        Check(boundary.LastMethod == HttpMethod.Patch && navigation.BackCount == beforeEditNavigation + 1,
            "Saving a newly created expense uses PATCH against its persisted ID");
        await detail.RefreshAsync();
        await list.RefreshAsync();
        Check(detail.ExpenseName == "Poprawiony wydatek" && detail.Total == ExpenseAmount.Format(40m, "PLN") &&
              detail.CanEdit && list.Expenses.Single().Name == detail.ExpenseName && list.Expenses[0].Total == detail.Total,
            "Detail and list refreshes reflect the persisted edit after returning from the editor");

        return passed;
    }

    private sealed class ExpenseBoundary : HttpMessageHandler
    {
        public Guid ThreadId { get; } = Guid.NewGuid();
        public Guid ExpenseId { get; } = Guid.NewGuid();
        public Guid UserId { get; } = Guid.NewGuid();
        public Guid MyMemberId { get; } = Guid.NewGuid();
        public Guid OtherMemberId { get; } = Guid.NewGuid();
        public Guid PlaceholderMemberId { get; } = Guid.NewGuid();
        public Guid PayerId { get; set; }
        public int SplitType { get; set; } = 1;
        public bool HasUnknownAllocation { get; set; }
        public bool DenyExpenseReads { get; set; }
        public int ExpenseReads { get; private set; }
        public int Mutations { get; private set; }
        public string? LastBody { get; private set; }
        public HttpMethod? LastMethod { get; private set; }
        public bool RejectMutations { get; set; }
        public ExpenseDetailsResponseDto? CreatedExpense { get; private set; }

        public ExpenseBoundary() => PayerId = MyMemberId;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var path = request.RequestUri!.AbsolutePath;
            object response;
            if (request.Method != HttpMethod.Get)
            {
                Mutations++;
                LastMethod = request.Method;
                LastBody = await request.Content!.ReadAsStringAsync(ct);
                if (RejectMutations)
                    return new HttpResponseMessage(HttpStatusCode.BadRequest)
                    {
                        Content = new StringContent("{\"status\":400,\"detail\":\"Expense rejected\"}", Encoding.UTF8, "application/json")
                    };
            }
            if (path.EndsWith("/currencies"))
                response = new[] { new { Id = 1, Code = "PLN", Name = "Polski złoty", Symbol = "zł", Precision = 2 } };
            else if (path.EndsWith("/settlements") && request.Method == HttpMethod.Get)
                response = Array.Empty<SettlementResponseDto>();
            else if (path.EndsWith("/settlements"))
                response = new SettlementResponseDto(Guid.NewGuid(), ThreadId, "PLN", MyMemberId, OtherMemberId, MyMemberId, 10m, DateTimeOffset.UtcNow);
            else if (path == $"/api/threads/{ThreadId}")
                response = new ThreadDetailsResponseDto(ThreadId, "Testowy rachunek", "PLN", new(1, "GROUP", "Group"),
                    DateTimeOffset.UtcNow,
                    [
                        new(MyMemberId, "Ja", UserId, new(1, "Admin"), ThreadId),
                        new(OtherMemberId, "Druga osoba", Guid.NewGuid(), new(2, "Member"), ThreadId),
                        new(PlaceholderMemberId, "Kontakt bez konta", null, new(2, "Member"), ThreadId)
                    ]);
            else if (path == $"/api/threads/{ThreadId}/expenses")
            {
                if (request.Method == HttpMethod.Post)
                {
                    var payload = JsonSerializer.Deserialize<CreateExpenseRequestDto>(LastBody!)!;
                    var id = Guid.NewGuid();
                    var items = MapItems(id, payload.Items ?? []);
                    var total = items.Sum(item => item.LineTotalOriginalCurrency);
                    CreatedExpense = new(id, payload.CreatedByThreadMemberId, ThreadId, payload.Name,
                        payload.OriginalCurrencyCode, "PLN", total, total, payload.ExpenseDate, DateTimeOffset.UtcNow,
                        items, (payload.Payers ?? []).Select(payer => new ExpensePayerResponseDto(id,
                            payer.ThreadMemberId, payer.AmountPaidOriginalCurrency, payer.AmountPaidOriginalCurrency)).ToList());
                    response = CreatedExpense;
                }
                else if (request.Method == HttpMethod.Get)
                    response = CreatedExpense is null ? Array.Empty<ExpensePreviewResponseDto>() :
                        new[] { new ExpensePreviewResponseDto(CreatedExpense.Id, ThreadId, CreatedExpense.Name,
                            CreatedExpense.OriginalCurrencyCode, 1m, CreatedExpense.TotalOriginalCurrency,
                            CreatedExpense.TotalThreadCurrency, CreatedExpense.ExpenseDate, CreatedExpense.UpdatedAt, CreatedExpense.UpdatedAt) };
                else throw new InvalidOperationException($"Unexpected expense method: {request.Method}");
            }
            else if (CreatedExpense is not null && path == $"/api/threads/{ThreadId}/expenses/{CreatedExpense.Id}")
            {
                if (request.Method == HttpMethod.Patch)
                {
                    var payload = JsonSerializer.Deserialize<ExpensePatchRequestDto>(LastBody!)!;
                    var items = payload.Items is null ? CreatedExpense.Items : MapItems(CreatedExpense.Id, payload.Items);
                    var payers = payload.Payers?.Select(payer => new ExpensePayerResponseDto(CreatedExpense.Id,
                        payer.ThreadMemberId, payer.AmountPaidOriginalCurrency, payer.AmountPaidOriginalCurrency)).ToList();
                    CreatedExpense = CreatedExpense with
                    {
                        Name = payload.Name ?? CreatedExpense.Name, Items = items, Payers = payers ?? CreatedExpense.Payers,
                        TotalOriginalCurrency = items.Sum(item => item.LineTotalOriginalCurrency),
                        TotalThreadCurrency = items.Sum(item => item.LineTotalThreadCurrency), UpdatedAt = DateTimeOffset.UtcNow
                    };
                }
                else if (request.Method == HttpMethod.Get) ExpenseReads++;
                else throw new InvalidOperationException($"Unexpected expense method: {request.Method}");
                response = CreatedExpense;
            }
            else if (path == $"/api/threads/{ThreadId}/expenses/{ExpenseId}")
            {
                if (request.Method == HttpMethod.Get)
                {
                    ExpenseReads++;
                    if (DenyExpenseReads)
                        return new HttpResponseMessage(HttpStatusCode.Forbidden)
                        {
                            Content = new StringContent("{\"status\":403,\"detail\":\"Access revoked\"}", Encoding.UTF8, "application/json")
                        };
                }
                var itemId = Guid.NewGuid();
                response = new ExpenseDetailsResponseDto(ExpenseId, MyMemberId, ThreadId, "Wydatek", "PLN", "PLN",
                    10m, 10m, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow,
                    [new(itemId, ExpenseId, 0, "Produkt", 10m, 1m, 10m, 10m, new(SplitType, "Equal"),
                        [
                            new(itemId, MyMemberId, 5m, 5m),
                            new(itemId, HasUnknownAllocation ? Guid.NewGuid() : OtherMemberId, 5m, 5m)
                        ])],
                    [new(ExpenseId, PayerId, 10m, 10m)]);
            }
            else throw new InvalidOperationException($"Unexpected test HTTP request: {request.Method} {path}");
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(response), Encoding.UTF8, "application/json")
            };
        }

        private static List<ExpenseItemResponseDto> MapItems(Guid expenseId, List<UpdateExpenseItemRequestDto> items)
            => items.Select(item =>
            {
                var itemId = Guid.NewGuid();
                var total = decimal.Round(item.UnitCostOriginalCurrency * item.Quantity, 2, MidpointRounding.ToEven);
                var share = total / item.AllocationThreadMemberIds.Count;
                return new ExpenseItemResponseDto(itemId, expenseId, item.Position, item.Name, item.UnitCostOriginalCurrency,
                    item.Quantity, total, total, new(item.SplitTypeId, "Equal"), item.AllocationThreadMemberIds.Select(memberId =>
                        new ExpenseItemAllocationResponseDto(itemId, memberId, share, share)).ToList());
            }).ToList();
    }

    private sealed class ExpenseSession : ISecureStorageService
    {
        public Guid? UserId { get; set; }
        public Task<Guid?> GetUserIdAsync() => Task.FromResult(UserId);
        public Task<string?> GetAccessTokenAsync() => Task.FromResult<string?>("expense-test");
        public Task SaveAuthSessionAsync(AuthResponse response) => Task.CompletedTask;
        public Task<Guid> GetOrCreateDeviceId() => Task.FromResult(Guid.Empty);
        public Task<Guid?> GetDeviceId() => Task.FromResult<Guid?>(Guid.Empty);
        public Task<string?> GetRefreshTokenAsync() => Task.FromResult<string?>(null);
        public Task<DateTimeOffset?> GetAccessTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
        public Task<DateTimeOffset?> GetRefreshTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
        public Task<Guid?> GetSessionIdAsync() => Task.FromResult<Guid?>(null);
        public Task ClearAuthSessionAsync() => Task.CompletedTask;
    }

    private sealed class ExpenseNavigationService : INavigationService
    {
        public int BackCount { get; private set; }
        public Task GoToAsync<TViewModel>() where TViewModel : class => Task.CompletedTask;
        public Task GoToAsync<TViewModel, TParameter>(TParameter parameter) where TViewModel : class => Task.CompletedTask;
        public Task GoToAndClearStackAsync<TViewModel>() where TViewModel : class => Task.CompletedTask;
        public Task GoBackAsync() { BackCount++; return Task.CompletedTask; }
    }

    private sealed class ExpensePopupService : IPopupService
    {
        public Task<TResult?> ShowAsync<TPopupViewModel, TParameter, TResult>(TParameter parameter) where TPopupViewModel : class
            => Task.FromResult(default(TResult));
        public Task ShowInfoAsync(string title, string message, string buttonText = "OK") => Task.CompletedTask;
        public Task ShowErrorAsync(string title, string message, string buttonText = "OK") => Task.CompletedTask;
        public Task<bool> ShowConfirmAsync(string title, string message, string accept = "OK", string cancel = "Anuluj") => Task.FromResult(true);
    }
}
