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
using PiggyApp.Expenses.Application.Expenses.Commands.UpdateExpense;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Repositories;

namespace PiggyApp.Expenses.Application.Settlements.Commands.CreateSettlement
{
    internal sealed class CreateSettlementCommandHandler(
        ISettlementRepository settlementRepository,
        IThreadClient threadClient,
        IThreadMemberClient threadMemberClient,
        IUnitOfWork unitOfWork,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        IMapper mapper,
        ILogger<CreateSettlementCommandHandler> logger) 
        : IRequestHandler<CreateSettlementCommand, ApplicationResult<SettlementResponseDto>>
    {
        public async Task<ApplicationResult<SettlementResponseDto>> Handle(
            CreateSettlementCommand request, CancellationToken ct)
        {
            logger.LogInformation("Handling {command}", nameof(CreateSettlementCommand));

            var now = dateTimeProvider.UtcNow;
            
            if (!userContext.IsAuthenticated || 
                !userContext.UserId.HasValue || 
                userContext.AccessToken is null)
                return Failure(new Unauthorized("User is not authorized"));
            var accessToken = userContext.AccessToken;

            var getThreadResult = await threadClient.GetThreadPreviewAsync(
                request.ThreadId, accessToken, ct);
            if (getThreadResult.IsFailure)
                return Failure(getThreadResult.Error!);

            var getCreatorThreadMembership =
                await threadMemberClient.GetThreadMemberAsync(
                    new GetThreadMemberQuery(request.ThreadId, userContext.UserId.Value),
                    accessToken,
                    ct);
            if (getCreatorThreadMembership.IsFailure)
                Failure(getCreatorThreadMembership.Error!);

            var createSettlementResult = Settlement.Create(
                request.ThreadId, 
                getThreadResult.Data!.CurrencyCode, 
                request.FromThreadMemberId, 
                request.ToThreadMemberId, 
                request.RecordedByThreadMemberId,
                request.Amount, 
                now);
            if (createSettlementResult.IsFailure)
                return Failure(createSettlementResult
                    .ToFailureApplicationResult<SettlementResponseDto>().Error!);

            var settlement = createSettlementResult.Value!;

            await settlementRepository.CreateSettlementAsync(settlement, ct);
            await unitOfWork.SaveChangesAsync(ct);

            logger.LogInformation(
                "Successfully completed command: {commandName}", 
                nameof(CreateSettlementCommand));

            return ApplicationResult<SettlementResponseDto>.Success(
                mapper.Map<SettlementResponseDto>(settlement));
        }

        private ApplicationResult<SettlementResponseDto> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "Failed to handle {CommandName}. Error: {ErrorName}. Description: {ErrorDescription}",
                nameof(CreateSettlementCommand),
                error.Name,
                error.Message);
            return ApplicationResult<SettlementResponseDto>.Failure(error);
        }
    }
}
