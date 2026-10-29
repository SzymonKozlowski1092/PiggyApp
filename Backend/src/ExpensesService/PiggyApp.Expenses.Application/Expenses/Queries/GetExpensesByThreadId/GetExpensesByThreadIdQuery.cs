using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Domain.Constants;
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
