using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Expenses.Requests;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Queries;

public sealed record GetExpensesQuery(Guid ThreadId, Guid? Cursor = null, int Count = 20) : IRequest<Result<List<ExpensePreviewResponseDto>>>;

