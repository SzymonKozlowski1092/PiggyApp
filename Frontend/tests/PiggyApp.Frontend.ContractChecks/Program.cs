using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.Threads;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Profile;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;
using PiggyApp.Frontend.Contracts.Expenses.Requests;
using PiggyApp.Frontend.Contracts.Threads.Requests;
using PiggyApp.Frontend.Core.Constants.Threads;
using PiggyApp.Frontend.Infrastructure.Extensions;

// Contract checks use an in-memory HTTP boundary; they never connect to a backend or mutate user data.
if (args.Contains("--receipt-import"))
{
    Console.WriteLine($"{await ReceiptImportChecks.RunAsync()} receipt import contract checks passed.");
    return;
}

if (args.Contains("--thread-invites"))
{
    Console.WriteLine($"{await ThreadInviteChecks.RunAsync()} thread invitation contract checks passed.");
    return;
}

if (args.Contains("--settlement-plan"))
{
    Console.WriteLine($"{await SettlementPlanChecks.RunAsync()} settlement plan contract checks passed.");
    return;
}

if (args.Contains("--session-refresh"))
{
    Console.WriteLine($"{await SessionRefreshChecks.RunAsync()} session refresh contract checks passed.");
    return;
}

if (args.Contains("--account-management"))
{
    var accountChecks = await AccountManagementChecks.RunAsync() + await AccountManagementViewModelChecks.RunAsync();
    Console.WriteLine($"{accountChecks} account management contract checks passed.");
    return;
}

var boundary = new HttpBoundary();
var services = new ServiceCollection();
services.AddSingleton<ISecureStorageService, TestSession>();
services.AddApiClients(ContractApi.BaseUrl);
services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => boundary));
using var provider = services.BuildServiceProvider();
var profiles = provider.GetRequiredService<IProfileApiClient>();
var threads = provider.GetRequiredService<IThreadsApiClient>();
var expenses = provider.GetRequiredService<IExpensesApiClient>();
var id = Guid.Parse("b872a1bd-f268-4e45-bca6-4b9371d5d255");
var other = Guid.Parse("d082b014-e035-4261-b526-f2344e913a49");
var passed = 0;

void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException(name);
    Console.WriteLine($"PASS {name}");
    passed++;
}

boundary.Json = $$"""{"userId":"{{id}}","username":"Test"}""";
using (var cancellation = new CancellationTokenSource())
{
    var result = await profiles.GetByIdAsync(id, cancellation.Token);
    Check(result.IsSuccess && result.Data!.Username == "Test" && result.Data.AvatarUrl is null,
        "Profile response without unsupported avatar is accepted");
    Check(boundary.Uri == $"{ContractApi.BaseUrl}/api/profiles/{id}" && boundary.HadCancelableToken,
        "GET cancellation is forwarded instead of becoming query parameters");
    Check(boundary.Authorization == "Bearer contract-test-token", "Authenticated requests carry the session bearer token");
}

boundary.Json = "{\"items\":[],\"totalPages\":0,\"totalItemsCount\":0,\"itemsFrom\":0,\"itemsTo\":0}";
await threads.GetPagedUserThreads(new GetUserThreadsParams("A&B", 2, 20, ThreadTypeFilter.Contact));
Check(boundary.Uri!.StartsWith($"{ContractApi.BaseUrl}/api/threads", StringComparison.Ordinal) &&
      boundary.Uri.Contains("SearchPhrase=A%26B") && boundary.Uri.Contains("PageNumber=2") && boundary.Uri.Contains("ThreadType=Contact"),
    "Thread search encodes text and preserves paging and contact filter");

boundary.Status = HttpStatusCode.NoContent;
boundary.Json = "";
var joined = await threads.UseInviteCodeAsync("AB12CD34");
Check(joined.IsSuccess && boundary.Method == "POST" && boundary.Uri!.EndsWith("/invite-codes/AB12CD34/use"),
    "Join consumes the existing eight-character invite endpoint and accepts 204");

boundary.Status = HttpStatusCode.OK;
boundary.Json = $$"""{"id":"{{id}}","threadId":"{{id}}","name":"Lunch","originalCurrencyCode":"PLN","threadCurrencyCode":"PLN","items":[],"payers":[]}""";
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pl-PL");
await expenses.UpdateAsync(id, other, new ExpensePatchRequestDto("Lunch",
    [new(id, 12.50m)], [new("Bread", 6.25m, 2m, 1, [id, other], 0)]));
using (var body = JsonDocument.Parse(boundary.Body!))
{
    var item = body.RootElement.GetProperty("Items")[0];
    Check(boundary.Method == "PATCH" && boundary.Uri == $"{ContractApi.BaseUrl}/api/threads/{id}/expenses/{other}"
        && item.GetProperty("UnitCostOriginalCurrency").GetDecimal() == 6.25m
        && item.GetProperty("SplitTypeId").GetInt32() == 1
        && item.GetProperty("AllocationThreadMemberIds").GetArrayLength() == 2
        && body.RootElement.GetProperty("Payers")[0].GetProperty("AmountPaidOriginalCurrency").GetDecimal() == 12.50m,
        "Expense PATCH serializes equal allocations, all payers and invariant decimal amounts");
}

boundary.Json = "[]";
await expenses.GetExpensesAsync(id, other, 20);
Check(boundary.Uri!.Contains($"Cursor={other}") && boundary.Uri.Contains("SortDirection=1") && boundary.Uri.Contains("Count=20"),
    "Expense continuation uses last expense ID and descending cursor contract");

boundary.Status = HttpStatusCode.Forbidden;
boundary.Json = "{\"title\":\"Forbidden\",\"status\":403,\"detail\":\"Only an existing payer may modify the expense\"}";
var denied = await expenses.GetByIdAsync(id, other);
Check(!denied.IsSuccess && denied.ErrorResponse?.Status == 403, "Permission failure remains a failure rather than an empty success");

boundary.Status = HttpStatusCode.OK;
boundary.Json = "not-json";
var malformed = await expenses.GetBalancesAsync(id);
Check(!malformed.IsSuccess, "Malformed financial response cannot produce a zero balance");

boundary.Json = "[]";
using (var cancellation = new CancellationTokenSource())
{
    cancellation.Cancel();
    var wasCancelled = false;
    try { await profiles.GetByIdAsync(id, cancellation.Token); }
    catch (OperationCanceledException) { wasCancelled = true; }
    Check(wasCancelled, "Intentional cancellation propagates to the viewmodel");
}

passed += await ExpenseChecks.RunAsync();
passed += await ReceiptImportChecks.RunAsync();
passed += await AuthSettingsChecks.RunAsync();
passed += await ThreadInviteChecks.RunAsync();
passed += await SettlementPlanChecks.RunAsync();
passed += await SessionRefreshChecks.RunAsync();
passed += await AccountManagementChecks.RunAsync();
passed += await AccountManagementViewModelChecks.RunAsync();
Console.WriteLine($"{passed} contract checks passed.");

internal static class ContractApi
{
    internal const string BaseUrl = "https://piggyapp.example.test";
}

sealed class HttpBoundary : HttpMessageHandler
{
    public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
    public string Json { get; set; } = "{}";
    public string? Uri { get; private set; }
    public string? Method { get; private set; }
    public string? Body { get; private set; }
    public string? Authorization { get; private set; }
    public bool HadCancelableToken { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Uri = request.RequestUri?.AbsoluteUri;
        Method = request.Method.Method;
        Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        Authorization = request.Headers.Authorization?.ToString();
        HadCancelableToken = cancellationToken.CanBeCanceled;
        return new HttpResponseMessage(Status) { Content = new StringContent(Json, Encoding.UTF8, "application/json") };
    }
}

sealed class TestSession : ISecureStorageService
{
    public Task<string?> GetAccessTokenAsync() => Task.FromResult<string?>("contract-test-token");
    public Task<Guid?> GetUserIdAsync() => Task.FromResult<Guid?>(Guid.Empty);
    public Task SaveAuthSessionAsync(AuthResponse response) => Task.CompletedTask;
    public Task<Guid> GetOrCreateDeviceId() => Task.FromResult(Guid.Empty);
    public Task<Guid?> GetDeviceId() => Task.FromResult<Guid?>(Guid.Empty);
    public Task<string?> GetRefreshTokenAsync() => Task.FromResult<string?>(null);
    public Task<DateTimeOffset?> GetAccessTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
    public Task<DateTimeOffset?> GetRefreshTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
    public Task<Guid?> GetSessionIdAsync() => Task.FromResult<Guid?>(null);
    public Task ClearAuthSessionAsync() => Task.CompletedTask;
}
