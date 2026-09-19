using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.CurrenciesService.Abstractions;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Abstractions;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Application.Expenses.Dtos;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Application.Expenses.CreateExpense
{
    internal class CreateExpenseCommandHandler(
        IExpenseRepository expenseRepository,
        ICurrencyCatalog currencyCatalog,
        ICurrenciesFxRateService currenciesFxRateService,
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

            //Creating expense original currency snapshot
            var currenciesResult = await currencyCatalog.GetByCodesAsync(
                [request.originalCurrencyCode, request.threadCurrencyCode], ct);
            if (currenciesResult.IsFailure)
                return Failure(currenciesResult.Error!);
            
            var originalCurrencyResult = CurrencySnapshot.Create(
                code: request.originalCurrencyCode,
                precision: currenciesResult.Data!.First(c => c.Code == request.originalCurrencyCode).Precision);
            if (originalCurrencyResult.IsFailure)
                return Failure(originalCurrencyResult.Error!.ToApplicationError());

            //Creating expense thread currency snapshot
            var threadCurrencyResult = CurrencySnapshot.Create(
                code: request.threadCurrencyCode,
                precision: currenciesResult.Data!.First(c => c.Code == request.threadCurrencyCode).Precision);
            if(threadCurrencyResult.IsFailure)
                return Failure(threadCurrencyResult.Error!.ToApplicationError());

            //Getting fx rate for original to thread currency
            var fxRateResult = await currenciesFxRateService.GetCurrencyFxRateAsync(
                originalCurrencyResult.Value!.Code.Value,
                threadCurrencyResult.Value!.Code.Value,
                ct);
            if(fxRateResult.IsFailure)
                return Failure(fxRateResult.Error!);

            var expenseResult = Expense.Create(
                request.name,
                originalCurrencyResult.Value,
                threadCurrencyResult.Value,
                fxRateResult.Data!.FxRate,
                request.expenseDate,
                request.createdByThreadMemberId,
                request.threadId,
                now);
            if(expenseResult.IsFailure)
                return ApplicationResult<ExpenseDetailsResponseDto>.Failure(
                    expenseResult.Error!.ToApplicationError());

            await expenseRepository.CreateAsync(expenseResult.Value!, ct);
            await unitOfWork.SaveChangesAsync();

            logger.LogInformation("|Expense created successfully|");

            return ApplicationResult<ExpenseDetailsResponseDto>.Success(expenseResult.Value);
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
