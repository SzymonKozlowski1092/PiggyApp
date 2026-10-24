using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Expenses.Commands.ParseExpenseReceipt
{
    public sealed record ParseExpenseReceiptCommand(Guid ThreadId, byte[] ReceiptPhoto)
        : IRequest<ApplicationResult<ExpenseReceiptDraftResponseDto>>
    {
        public const int MaxReceiptPhotoBytes = 10 * 1024 * 1024;
    }
}
