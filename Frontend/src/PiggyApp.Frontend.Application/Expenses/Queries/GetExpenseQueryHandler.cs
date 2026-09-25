using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Queries;

internal sealed class GetExpenseQueryHandler(IExpensesApiClient client)
    : IRequestHandler<GetExpenseQuery, Result<ExpenseDetailsResponseDto>>
{
    public async Task<Result<ExpenseDetailsResponseDto>> Handle(GetExpenseQuery request, CancellationToken ct)
    {
        var response = await client.GetByIdAsync(request.ThreadId, request.ExpenseId, ct);
        return response.IsSuccess
            ? Result<ExpenseDetailsResponseDto>.Success(response.Data!)
            : Result<ExpenseDetailsResponseDto>.Failure(response.ToAppError("Nie udało się pobrać wydatku."));
    }
}

