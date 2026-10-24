using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Commands;

internal sealed class ParseExpenseReceiptCommandHandler(IExpensesApiClient client)
    : IRequestHandler<ParseExpenseReceiptCommand, Result<ExpenseReceiptDraftResponseDto>>
{
    public async Task<Result<ExpenseReceiptDraftResponseDto>> Handle(ParseExpenseReceiptCommand request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (request.ThreadId == Guid.Empty)
            return Result<ExpenseReceiptDraftResponseDto>.Failure(new AppError(400, "Nie wybrano wątku wydatku."));

        if (request.ReceiptPhoto is not { Length: > 0 })
            return Result<ExpenseReceiptDraftResponseDto>.Failure(new AppError(400, "Wybierz zdjęcie paragonu."));

        if (request.ReceiptPhoto.Length > ParseExpenseReceiptCommand.MaxReceiptPhotoBytes)
            return Result<ExpenseReceiptDraftResponseDto>.Failure(new AppError(413, "Zdjęcie paragonu nie może przekraczać 10 MiB."));

        if (!string.Equals(request.ContentType, "image/jpeg", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(request.ContentType, "image/png", StringComparison.OrdinalIgnoreCase))
            return Result<ExpenseReceiptDraftResponseDto>.Failure(new AppError(415, "Wybierz zdjęcie paragonu w formacie JPEG lub PNG."));

        var response = await client.ParseReceiptAsync(request.ThreadId, request.ReceiptPhoto, request.ContentType, ct);
        ct.ThrowIfCancellationRequested();

        return response.IsSuccess
            ? Result<ExpenseReceiptDraftResponseDto>.Success(response.Data!)
            : Result<ExpenseReceiptDraftResponseDto>.Failure(response.ToAppError("Nie udało się odczytać paragonu."));
    }
}
