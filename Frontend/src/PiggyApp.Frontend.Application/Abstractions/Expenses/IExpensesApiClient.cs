using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.Expenses.Requests;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Abstractions.Expenses;

public interface IExpensesApiClient
{
    Task<ApiResult<List<ExpensePreviewResponseDto>>> GetExpensesAsync(Guid threadId, Guid? cursor = null, int count = 20, CancellationToken ct = default);
    Task<ApiResult<ExpenseDetailsResponseDto>> GetByIdAsync(Guid threadId, Guid expenseId, CancellationToken ct = default);
    Task<ApiResult<ExpenseDetailsResponseDto>> CreateAsync(Guid threadId, CreateExpenseRequestDto request, CancellationToken ct = default);
    Task<ApiResult<ExpenseReceiptDraftResponseDto>> ParseReceiptAsync(Guid threadId, byte[] receiptPhoto, string contentType, CancellationToken ct = default);
    Task<ApiResult<ExpenseDetailsResponseDto>> UpdateAsync(Guid threadId, Guid expenseId, ExpensePatchRequestDto request, CancellationToken ct = default);
    Task<ApiResult<ThreadBalancesResponseDto>> GetBalancesAsync(Guid threadId, CancellationToken ct = default);
    Task<ApiResult<List<SettlementResponseDto>>> GetSettlementsAsync(Guid threadId, Guid? cursor = null, int count = 20, CancellationToken ct = default);
    Task<ApiResult<SettlementResponseDto>> CreateSettlementAsync(Guid threadId, CreateSettlementRequestDto request, CancellationToken ct = default);
}
