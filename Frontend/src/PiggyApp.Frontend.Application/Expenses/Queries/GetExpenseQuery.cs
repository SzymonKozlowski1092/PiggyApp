using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Expenses.Requests;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Queries;

public sealed record GetExpenseQuery(Guid ThreadId, Guid ExpenseId) : IRequest<Result<ExpenseDetailsResponseDto>>;

