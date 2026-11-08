using MediatR;
using PiggyApp.Shared.Abstractions.Services.Ocr.Services;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Expenses.Commands.ParseExpenseReceipt
{
    internal sealed class ParseExpenseReceiptCommandHandler(
        IReceiptParser receiptParser,
        IThreadClient threadClient,
        IUserContext userContext)
        : IRequestHandler<ParseExpenseReceiptCommand, ApplicationResult<ExpenseReceiptDraftResponseDto>>
    {
        public async Task<ApplicationResult<ExpenseReceiptDraftResponseDto>> Handle(
            ParseExpenseReceiptCommand request, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue
                || string.IsNullOrWhiteSpace(userContext.AccessToken))
            {
                return ApplicationResult<ExpenseReceiptDraftResponseDto>.Failure(
                    new Unauthorized("The user is not authenticated."));
            }

            var threadResult = await threadClient.GetThreadPreviewAsync(
                request.ThreadId, userContext.AccessToken, ct);
            ct.ThrowIfCancellationRequested();
            if (threadResult.IsFailure)
                return ApplicationResult<ExpenseReceiptDraftResponseDto>.Failure(threadResult.Error!);

            var receiptResult = await receiptParser.ParseReceiptAsync(request.ReceiptPhoto, ct);
            ct.ThrowIfCancellationRequested();
            if (receiptResult.IsFailure)
                return ApplicationResult<ExpenseReceiptDraftResponseDto>.Failure(receiptResult.Error!);

            var receipt = receiptResult.Data!;
            var items = receipt.Items.Select((item, position) => new ExpenseReceiptItemDraftResponseDto(
                item.Name,
                item.UnitPrice,
                item.Quantity,
                item.Total,
                position)).ToList();

            return ApplicationResult<ExpenseReceiptDraftResponseDto>.Success(new ExpenseReceiptDraftResponseDto(
                request.ThreadId, null, receipt.CurrencyCode, receipt.Date, items,
                receipt.RequiresReview || receipt.Items.Any(item =>
                    item.Total is null || item.Quantity is null || item.UnitPrice is null)));
        }
    }
}
