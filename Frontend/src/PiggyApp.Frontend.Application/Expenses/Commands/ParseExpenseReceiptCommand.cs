using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Commands;

public sealed record ParseExpenseReceiptCommand(Guid ThreadId, byte[] ReceiptPhoto, string ContentType)
    : IRequest<Result<ExpenseReceiptDraftResponseDto>>
{
    public const int MaxReceiptPhotoBytes = 10 * 1024 * 1024;
}
