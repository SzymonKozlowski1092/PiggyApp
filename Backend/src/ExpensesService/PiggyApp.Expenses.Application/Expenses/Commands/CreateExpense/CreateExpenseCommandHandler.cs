using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Abstractions;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Domain.Models.ExpenseItems;
using PiggyApp.Expenses.Domain.Models.Payers;
using PiggyApp.Expenses.Domain.Repositories;

namespace PiggyApp.Expenses.Application.Expenses.Commands.CreateExpense
{
    internal class CreateExpenseCommandHandler(
        IExpenseRepository expenseRepository,
        IThreadClient threadClient,
        IExpenseFactory expenseFactory,
        IMapper mapper,
        IDateTimeProvider dateTimeProvider,
        IUserContext userContext,
        IUnitOfWork unitOfWork,
        ILogger<CreateExpenseCommandHandler> logger)
        : IRequestHandler<CreateExpenseCommand, ApplicationResult<ExpenseDetailsResponseDto>>
    {
        public async Task<ApplicationResult<ExpenseDetailsResponseDto>> Handle(
            CreateExpenseCommand request, CancellationToken ct)
        {
            logger.LogInformation("Handling {command}", nameof(CreateExpenseCommand));

            var now = dateTimeProvider.UtcNow;

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue || userContext.AccessToken is null)
                return Failure(new Unauthorized("User is not authenticated"));

            // This method also checks whether the caller can access the thread.
            var getThreadResult = await threadClient.GetThreadPreviewAsync(
                request.ThreadId, userContext.AccessToken, ct);
            if (getThreadResult.IsFailure)
                return Failure(getThreadResult.Error!);

            var expenseResult = await expenseFactory.CreateAsync(
                request.Name,
                request.OriginalCurrencyCode,
                getThreadResult.Data!.CurrencyCode,
                request.ExpenseDate,
                request.CreatedByThreadMemberId,
                request.ThreadId,
                now,
                ct);
            if (expenseResult.IsFailure)
                return Failure(expenseResult.Error!);

            var expense = expenseResult.Data!;
            var updateResult = expense.Update(
                payers: request.Payers is null ? null : mapper.Map<List<CreatePayer>>(request.Payers),
                items: request.Items is null ? null : mapper.Map<List<CreateExpenseItem>>(request.Items),
                editedAt: now);
            if (updateResult.IsFailure)
                return Failure(updateResult.ToFailureApplicationResult().Error!);

            await expenseRepository.CreateAsync(expense, ct);
            await unitOfWork.SaveChangesAsync(ct);

            // Load reference data for the newly created items before returning their details.
            var savedExpense = await expenseRepository.GetByIdAsync(expense.Id, ct);

            logger.LogInformation("|Expense created successfully|");

            return ApplicationResult<ExpenseDetailsResponseDto>.Success(mapper.Map<ExpenseDetailsResponseDto>(savedExpense!));
        }

        private ApplicationResult<ExpenseDetailsResponseDto> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "Failed to handle {CommandName}. Error: {ErrorName}. Description: {ErrorDescription}",
                nameof(CreateExpenseCommand),
                error.Name,
                error.Message);

            return ApplicationResult<ExpenseDetailsResponseDto>.Failure(error);
        }
    }
}
