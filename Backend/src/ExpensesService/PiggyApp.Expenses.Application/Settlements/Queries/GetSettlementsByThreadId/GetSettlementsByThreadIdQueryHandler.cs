using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;
using PiggyApp.Expenses.Domain.Repositories;

namespace PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementsByThreadId
{
    internal sealed class GetSettlementsByThreadIdQueryHandler(
        IUserContext userContext,
        IThreadMemberClient threadMemberClient,
        ISettlementRepository settlementRepository,
        IMapper mapper,
        ILogger<GetSettlementsByThreadIdQueryHandler> logger)
        : IRequestHandler<GetSettlementsByThreadIdQuery, ApplicationResult<List<SettlementResponseDto>>>
    {
        public async Task<ApplicationResult<List<SettlementResponseDto>>> Handle(
            GetSettlementsByThreadIdQuery request, CancellationToken ct)
        {
            logger.LogInformation("Handling query: {QueryName}", nameof(GetSettlementsByThreadIdQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue || userContext.AccessToken is null)
                return Failure(new Unauthorized("The user is not authenticated."));

            var threadMemberResult = await threadMemberClient.GetThreadMemberAsync(
                new GetThreadMemberQuery(request.ThreadId, userContext.UserId.Value),
                userContext.AccessToken,
                ct);
            if (threadMemberResult.IsFailure)
                return Failure(threadMemberResult.Error!);

            var settlements = await settlementRepository.GetThreadSettlementsAsync(
                request.ThreadId, request.Cursor, request.Count, request.SortDirection, request.ThreadMemberId, ct);

            return ApplicationResult<List<SettlementResponseDto>>.Success(
                mapper.Map<List<SettlementResponseDto>>(settlements));
        }

        private ApplicationResult<List<SettlementResponseDto>> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "Failed to handle {QueryName}. Error: {ErrorName}. Description: {ErrorDescription}",
                nameof(GetSettlementsByThreadIdQuery),
                error.Name,
                error.Message);
            return ApplicationResult<List<SettlementResponseDto>>.Failure(error);
        }
    }
}
