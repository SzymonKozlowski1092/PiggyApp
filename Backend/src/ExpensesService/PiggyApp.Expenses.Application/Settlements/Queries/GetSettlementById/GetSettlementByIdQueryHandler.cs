using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMember;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Shared.Utils.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;
using PiggyApp.Expenses.Domain.Repositories;

namespace PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementById
{
    internal sealed class GetSettlementByIdQueryHandler(
        IUserContext userContext,
        IThreadMemberClient threadMemberClient,
        ISettlementRepository settlementRepository,
        IMapper mapper,
        ILogger<GetSettlementByIdQueryHandler> logger)
        : IRequestHandler<GetSettlementByIdQuery, ApplicationResult<SettlementResponseDto>>
    {
        public async Task<ApplicationResult<SettlementResponseDto>> Handle(
            GetSettlementByIdQuery request, CancellationToken ct)
        {
            logger.LogInformation("Handling query: {QueryName}", nameof(GetSettlementByIdQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue || userContext.AccessToken is null)
                return Failure(new Unauthorized("The user is not authenticated."));

            var settlement = await settlementRepository.GetByIdAsync(request.SettlementId, ct);
            if (settlement is null || settlement.ThreadId != request.ThreadId)
                return Failure(new NotFound($"Not found settlement with id: {request.SettlementId}"));

            var threadMemberResult = await threadMemberClient.GetThreadMemberAsync(
                new GetThreadMemberQuery(request.ThreadId, userContext.UserId.Value),
                userContext.AccessToken,
                ct);
            if (threadMemberResult.IsFailure)
                return Failure(threadMemberResult.Error!);

            return ApplicationResult<SettlementResponseDto>.Success(
                mapper.Map<SettlementResponseDto>(settlement));
        }

        private ApplicationResult<SettlementResponseDto> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "Failed to handle {QueryName}. Error: {ErrorName}. Description: {ErrorDescription}",
                nameof(GetSettlementByIdQuery),
                error.Name,
                error.Message);
            return ApplicationResult<SettlementResponseDto>.Failure(error);
        }
    }
}
