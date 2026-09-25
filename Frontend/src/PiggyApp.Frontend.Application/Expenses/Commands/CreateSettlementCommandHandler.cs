using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Commands;

internal sealed class CreateSettlementCommandHandler(IExpensesApiClient client)
    : IRequestHandler<CreateSettlementCommand, Result<SettlementResponseDto>>
{
    public async Task<Result<SettlementResponseDto>> Handle(CreateSettlementCommand request, CancellationToken ct)
    {
        var response = await client.CreateSettlementAsync(request.ThreadId, request.Payload, ct);
        return response.IsSuccess
            ? Result<SettlementResponseDto>.Success(response.Data!)
            : Result<SettlementResponseDto>.Failure(response.ToAppError("Nie udało się odnotować spłaty."));
    }
}

