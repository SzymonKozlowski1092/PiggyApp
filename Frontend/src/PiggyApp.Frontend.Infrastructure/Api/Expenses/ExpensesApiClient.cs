using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.Expenses.Requests;
using PiggyApp.Frontend.Contracts.Expenses.Responses;
using PiggyApp.Frontend.Infrastructure.Api.Common;
using System.Net.Http.Headers;

namespace PiggyApp.Frontend.Infrastructure.Api.Expenses;

internal sealed class ExpensesApiClient(HttpClient httpClient)
    : BaseApiClient(httpClient, timeout: TimeSpan.FromMinutes(2)), IExpensesApiClient
{
    public Task<ApiResult<List<ExpensePreviewResponseDto>>> GetExpensesAsync(Guid threadId, Guid? cursor = null, int count = 20, CancellationToken ct = default)
        => SendAsync<List<ExpensePreviewResponseDto>>(HttpMethod.Get, $"threads/{threadId}/expenses", new { Cursor = cursor, Count = count, SortDirection = 1 }, ct);

    public Task<ApiResult<ExpenseDetailsResponseDto>> GetByIdAsync(Guid threadId, Guid expenseId, CancellationToken ct = default)
        => SendAsync<ExpenseDetailsResponseDto>(HttpMethod.Get, $"threads/{threadId}/expenses/{expenseId}", queryParams: null, ct: ct);

    public Task<ApiResult<ExpenseDetailsResponseDto>> UpdateAsync(Guid threadId, Guid expenseId, ExpensePatchRequestDto request, CancellationToken ct = default)
        => SendAsync<ExpenseDetailsResponseDto, ExpensePatchRequestDto>(HttpMethod.Patch, $"threads/{threadId}/expenses/{expenseId}", request, ct);

    public Task<ApiResult<ExpenseDetailsResponseDto>> CreateAsync(Guid threadId, CreateExpenseRequestDto request, CancellationToken ct = default)
        => SendAsync<ExpenseDetailsResponseDto, CreateExpenseRequestDto>(HttpMethod.Post, $"threads/{threadId}/expenses", request, ct);

    public async Task<ApiResult<ExpenseReceiptDraftResponseDto>> ParseReceiptAsync(
        Guid threadId, byte[] receiptPhoto, string contentType, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent();
        using var photo = new ByteArrayContent(receiptPhoto);
        photo.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        var fileName = string.Equals(contentType, "image/png", StringComparison.OrdinalIgnoreCase)
            ? "receipt.png"
            : "receipt.jpg";
        content.Add(photo, "receiptPhoto", fileName);

        return await SendAsync<ExpenseReceiptDraftResponseDto, MultipartFormDataContent>(
            HttpMethod.Post, $"threads/{threadId}/expenses/receipt-draft", content, ct);
    }

    public Task<ApiResult<ThreadBalancesResponseDto>> GetBalancesAsync(Guid threadId, CancellationToken ct = default)
        => SendAsync<ThreadBalancesResponseDto>(HttpMethod.Get, $"threads/{threadId}/balances", queryParams: null, ct: ct);

    public Task<ApiResult<List<SettlementResponseDto>>> GetSettlementsAsync(Guid threadId, Guid? cursor = null, int count = 20, CancellationToken ct = default)
        => SendAsync<List<SettlementResponseDto>>(HttpMethod.Get, $"threads/{threadId}/settlements", new { Cursor = cursor, Count = count, SortDirection = 1 }, ct);

    public Task<ApiResult<SettlementResponseDto>> CreateSettlementAsync(Guid threadId, CreateSettlementRequestDto request, CancellationToken ct = default)
        => SendAsync<SettlementResponseDto, CreateSettlementRequestDto>(HttpMethod.Post, $"threads/{threadId}/settlements", request, ct);
}
