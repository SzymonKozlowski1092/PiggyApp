using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Queries;

internal sealed class GetSettlementsQueryHandler(IExpensesApiClient client)
    : IRequestHandler<GetSettlementsQuery, Result<List<SettlementResponseDto>>>
{
    public async Task<Result<List<SettlementResponseDto>>> Handle(GetSettlementsQuery request, CancellationToken ct)
    {
        var response = await client.GetSettlementsAsync(request.ThreadId, request.Cursor, request.Count, ct);
        return response.IsSuccess
            ? Result<List<SettlementResponseDto>>.Success(response.Data!)
            : Result<List<SettlementResponseDto>>.Failure(response.ToAppError("Nie udało się pobrać spłat."));
    }
}

