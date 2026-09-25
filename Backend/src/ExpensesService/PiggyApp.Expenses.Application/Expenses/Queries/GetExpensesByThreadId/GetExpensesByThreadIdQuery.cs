using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetExpensesByThreadId
{
    public sealed record GetExpensesByThreadIdQuery(
        Guid ThreadId,
        Guid? Cursor = null,
        int Count = 20,
        SortDirection SortDirection = SortDirection.Descending)
        : IRequest<ApplicationResult<List<ExpensePreviewResponseDto>>>;
}
