using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetBalances
{
    public sealed record GetBalancesQuery(
        Guid ThreadId) : IRequest<ApplicationResult<ThreadBalancesResponseDto>>;
}
