using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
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

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
                return Failure(new Unauthorized("The user is not authenticated."));

            var expense = await expenseRepository.GetByIdAsync(request.ExpenseId, ct);
            if (expense is null)
                return Failure(new NotFound($"Not found expense with id: {request.ExpenseId}"));

            var threadMemberResult = await threadMemberClient.GetThreadMemberAsync(
                new GetThreadMemberQuery(expense.ThreadId, userContext.UserId.Value), 
                userContext.AccessToken!, ct);
            if (threadMemberResult.IsFailure)
                return Failure(threadMemberResult.Error!);

            if (!authorizationService.CanUserModifyExpense(expense, threadMemberResult.Data!.Id))
                return Failure(new Forbidden("You do not have permission to perform this operation"));

            var updateResult = expense.Update(
                request.Name,
                mapper.Map<List<CreatePayer>>(request.Payers),
                mapper.Map<List<CreateExpenseItem>>(request.Items),
                now);

            await unitOfWork.SaveChangesAsync(ct);

            return updateResult.IsSuccess
                ? ApplicationResult<ExpenseDetailsResponseDto>.Success(
                    mapper.Map<ExpenseDetailsResponseDto>(expense))
                : Failure(updateResult.ToFailureApplicationResult().Error!);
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
