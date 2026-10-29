using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMember;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Shared.Utils.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Abstractions;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Domain.Models.ExpenseItems;
using PiggyApp.Expenses.Domain.Models.Payers;
using PiggyApp.Expenses.Domain.Repositories;

namespace PiggyApp.Expenses.Application.Expenses.Commands.UpdateExpense
{
    internal sealed class UpdateExpenseCommandHandler(
        IExpenseRepository expenseRepository,
        IUnitOfWork unitOfWork,
        IThreadMemberClient threadMemberClient,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        IExpenseAuthorizationService authorizationService,
        IMapper mapper,
        ILogger<UpdateExpenseCommandHandler> logger)
        : IRequestHandler<UpdateExpenseCommand, ApplicationResult<ExpenseDetailsResponseDto>>
    {
        public async Task<ApplicationResult<ExpenseDetailsResponseDto>> Handle(
            UpdateExpenseCommand request, CancellationToken ct)
        {
            logger.LogInformation("|Handling {commandName}|", nameof(UpdateExpenseCommand));

            var now = dateTimeProvider.UtcNow;

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue || userContext.AccessToken is null)
                return Failure(new Unauthorized("The user is not authenticated."));

            var expense = await expenseRepository.GetByIdAsync(request.ExpenseId, ct);
            if (expense is null || expense.DeletedAt.HasValue || expense.ThreadId != request.ThreadId)
                return Failure(new NotFound($"Not found expense with id: {request.ExpenseId}"));

            var threadMemberResult = await threadMemberClient.GetThreadMemberAsync(
                new GetThreadMemberQuery(request.ThreadId, userContext.UserId.Value), 
                userContext.AccessToken, ct);
            if (threadMemberResult.IsFailure)
                return Failure(threadMemberResult.Error!);

            if (!authorizationService.CanUserModifyExpense(expense, threadMemberResult.Data!.Id))
                return Failure(new Forbidden("You do not have permission to perform this operation"));

            var updateResult = expense.Update(
                request.Name,
                request.Payers is null ? null : mapper.Map<List<CreatePayer>>(request.Payers),
                request.Items is null ? null : mapper.Map<List<CreateExpenseItem>>(request.Items),
                now);
            if (updateResult.IsFailure)
                return Failure(updateResult.ToFailureApplicationResult().Error!);

            await unitOfWork.SaveChangesAsync(ct);

            // Replacement items need their reference data loaded, just like freshly created items.
            var savedExpense = await expenseRepository.GetByIdAsync(expense.Id, ct);

            return ApplicationResult<ExpenseDetailsResponseDto>.Success(
                mapper.Map<ExpenseDetailsResponseDto>(savedExpense!));
        }

        private ApplicationResult<ExpenseDetailsResponseDto> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "Failed to handle {CommandName}. Error: {ErrorName}. Description: {ErrorDescription}",
                nameof(UpdateExpenseCommand),
                error.Name,
                error.Message);
            return ApplicationResult<ExpenseDetailsResponseDto>.Failure(error);
        }
    }
}
