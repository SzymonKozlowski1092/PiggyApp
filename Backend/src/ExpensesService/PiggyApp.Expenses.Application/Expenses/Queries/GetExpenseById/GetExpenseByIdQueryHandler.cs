using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Domain.Repositories;

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetExpenseById
{
    internal sealed class GetExpenseByIdQueryHandler(
        IUserContext userContext,
        IThreadMemberClient threadMemberClient,
        IExpenseRepository expenseRepository,
        IMapper mapper,
        ILogger<GetExpenseByIdQueryHandler> logger)
        : IRequestHandler<GetExpenseByIdQuery, ApplicationResult<ExpenseDetailsResponseDto>>
    {
        public async Task<ApplicationResult<ExpenseDetailsResponseDto>> Handle(
            GetExpenseByIdQuery request, CancellationToken ct)
        {
            logger.LogInformation("Handling query: {QueryName}", nameof(GetExpenseByIdQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue || userContext.AccessToken is null)
                return Failure(new Unauthorized("The user is not authenticated."));

            var expense = await expenseRepository.GetByIdAsync(request.ExpenseId, ct);
            if (expense is null || expense.DeletedAt.HasValue || expense.ThreadId != request.ThreadId)
                return Failure(new NotFound($"Not found expense with id: {request.ExpenseId}"));

            var threadMemberResult = await threadMemberClient.GetThreadMemberAsync(
                new GetThreadMemberQuery(request.ThreadId, userContext.UserId.Value),
                userContext.AccessToken,
                ct);
            if (threadMemberResult.IsFailure)
                return Failure(threadMemberResult.Error!);

            return ApplicationResult<ExpenseDetailsResponseDto>.Success(
                mapper.Map<ExpenseDetailsResponseDto>(expense));
        }

        private ApplicationResult<ExpenseDetailsResponseDto> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "Failed to handle {QueryName}. Error: {ErrorName}. Description: {ErrorDescription}",
                nameof(GetExpenseByIdQuery),
                error.Name,
                error.Message);
            return ApplicationResult<ExpenseDetailsResponseDto>.Failure(error);
        }
    }
}
