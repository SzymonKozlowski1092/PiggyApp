using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Queries;

internal sealed class GetThreadBalancesQueryHandler(IExpensesApiClient client)
    : IRequestHandler<GetThreadBalancesQuery, Result<ThreadBalancesResponseDto>>
{
    public async Task<Result<ThreadBalancesResponseDto>> Handle(GetThreadBalancesQuery request, CancellationToken ct)
    {
        var response = await client.GetBalancesAsync(request.ThreadId, ct);
        return response.IsSuccess
            ? Result<ThreadBalancesResponseDto>.Success(response.Data!)
            : Result<ThreadBalancesResponseDto>.Failure(response.ToAppError("Nie udało się pobrać salda."));
    }
}

