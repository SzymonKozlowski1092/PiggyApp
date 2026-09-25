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

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetExpensesByThreadId
{
    internal sealed class GetExpensesByThreadIdQueryHandler(
        IUserContext userContext,
        IThreadMemberClient threadMemberClient,
        IExpenseRepository expenseRepository,
        IMapper mapper,
        ILogger<GetExpensesByThreadIdQueryHandler> logger)
        : IRequestHandler<GetExpensesByThreadIdQuery, ApplicationResult<List<ExpensePreviewResponseDto>>>
    {
        public async Task<ApplicationResult<List<ExpensePreviewResponseDto>>> Handle(
            GetExpensesByThreadIdQuery request, CancellationToken ct)
        {
            logger.LogInformation("Handling query: {QueryName}", nameof(GetExpensesByThreadIdQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue)
                return Failure(new Unauthorized("The user is not authenticated."));

            var threadMemberResult = await threadMemberClient.GetThreadMemberAsync(
                new GetThreadMemberQuery(request.ThreadId, userContext.UserId.Value),
                userContext.AccessToken!,
                ct);
            if (threadMemberResult.IsFailure)
                return Failure(threadMemberResult.Error!);

            var expenses = await expenseRepository.GetThreadExpensesAsync(
                request.ThreadId, request.Cursor, request.Count, request.SortDirection, ct);

            return ApplicationResult<List<ExpensePreviewResponseDto>>.Success(
                mapper.Map<List<ExpensePreviewResponseDto>>(expenses));
        }

        private ApplicationResult<List<ExpensePreviewResponseDto>> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "Failed to handle {QueryName}. Error: {ErrorName}. Description: {ErrorDescription}",
                nameof(GetExpensesByThreadIdQuery),
                error.Name,
                error.Message);
            return ApplicationResult<List<ExpensePreviewResponseDto>>.Failure(error);
        }
    }
}
