using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementsByThreadId
{
    public sealed record GetSettlementsByThreadIdQuery(
        Guid ThreadId,
        Guid? Cursor = null,
        int Count = 20,
        SortDirection SortDirection = SortDirection.Descending,
        Guid? ThreadMemberId = null)
        : IRequest<ApplicationResult<List<SettlementResponseDto>>>;
}
