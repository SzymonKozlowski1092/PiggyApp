using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementById
{
    public sealed record GetSettlementByIdQuery(
        Guid ThreadId,
        Guid SettlementId)
        : IRequest<ApplicationResult<SettlementResponseDto>>;
}
