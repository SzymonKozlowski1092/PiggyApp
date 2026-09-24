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

            if(!userContext.IsAuthenticated || !userContext.UserId.HasValue)
                return Failure(new Unauthorized("User is not authenticated"));
            var userId = userContext.UserId.Value;

            // This method also checks whether the caller can access the thread.
            var getThreadResult = await threadClient.GetThreadPreviewAsync(
                request.ThreadId, userContext.AccessToken!, ct);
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

            await expenseRepository.CreateAsync(expenseResult.Data!, ct);
            await unitOfWork.SaveChangesAsync(ct);

            logger.LogInformation("|Expense created successfully|");

            return ApplicationResult<ExpenseDetailsResponseDto>.Success(mapper.Map<ExpenseDetailsResponseDto>(expenseResult.Data));
        }

        private ApplicationResult<ExpenseDetailsResponseDto> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "=============================================================" +
                "|FAILED TO HANDLE {command}|\n" +
                "|REASON {error}|" +
                "|DETAILS {details}|" +
                "==============================================================", 
                nameof(CreateExpenseCommand), error.Name, error.Message);

            return ApplicationResult<ExpenseDetailsResponseDto>.Failure(error);
        }
    }
}
