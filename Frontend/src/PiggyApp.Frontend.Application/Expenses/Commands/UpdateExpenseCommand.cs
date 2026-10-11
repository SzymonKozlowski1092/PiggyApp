using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Expenses.Requests;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Commands;

public sealed record UpdateExpenseCommand(Guid ThreadId, Guid ExpenseId, ExpensePatchRequestDto Payload) : IRequest<Result<ExpenseDetailsResponseDto>>;

