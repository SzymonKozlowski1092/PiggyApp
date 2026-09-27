using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Expenses;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Commands;

internal sealed class CreateExpenseCommandHandler(IExpensesApiClient client)
    : IRequestHandler<CreateExpenseCommand, Result<ExpenseDetailsResponseDto>>
{
    public async Task<Result<ExpenseDetailsResponseDto>> Handle(CreateExpenseCommand request, CancellationToken ct)
    {
        var response = await client.CreateAsync(request.ThreadId, request.Payload, ct);
        return response.IsSuccess
            ? Result<ExpenseDetailsResponseDto>.Success(response.Data!)
            : Result<ExpenseDetailsResponseDto>.Failure(response.ToAppError("Nie udało się utworzyć wydatku."));
    }
}
