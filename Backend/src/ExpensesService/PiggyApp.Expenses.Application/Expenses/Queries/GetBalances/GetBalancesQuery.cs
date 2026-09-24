using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetBalances
{
    public sealed record GetBalancesQuery(
        Guid ThreadId) : IRequest<ApplicationResult<List<MemberBalanceResponseDto>>>;
}
