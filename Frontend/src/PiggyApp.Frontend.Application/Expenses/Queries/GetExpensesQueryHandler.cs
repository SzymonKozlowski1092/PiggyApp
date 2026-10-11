using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Queries;

internal sealed class GetExpensesQueryHandler(IExpensesApiClient client)
    : IRequestHandler<GetExpensesQuery, Result<List<ExpensePreviewResponseDto>>>
{
    public async Task<Result<List<ExpensePreviewResponseDto>>> Handle(GetExpensesQuery request, CancellationToken ct)
    {
        var response = await client.GetExpensesAsync(request.ThreadId, request.Cursor, request.Count, ct);
        return response.IsSuccess
            ? Result<List<ExpensePreviewResponseDto>>.Success(response.Data!)
            : Result<List<ExpensePreviewResponseDto>>.Failure(response.ToAppError("Nie udało się pobrać wydatków."));
    }
}

