using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetExpenseById
{
    public sealed record GetExpenseByIdQuery(Guid ThreadId, Guid ExpenseId)
        : IRequest<ApplicationResult<ExpenseDetailsResponseDto>>;
}
