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
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Repositories;

namespace PiggyApp.Expenses.Application.Settlements.Commands.CreateSettlement
{
    internal sealed class CreateSettlementCommandHandler(
        ISettlementRepository settlementRepository,
        IThreadMemberClient threadMemberClient,
        IUnitOfWork unitOfWork,
        IUserContext userContext,
        IDateTimeProvider dateTimeProvider,
        IMapper mapper,
        ILogger<CreateSettlementCommandHandler> logger) 
        : IRequestHandler<CreateSettlementCommand, ApplicationResult<SettlementDetailsResponseDto>>
    {
        public async Task<ApplicationResult<SettlementDetailsResponseDto>> Handle(
            CreateSettlementCommand request, CancellationToken ct)
        {
            logger.LogInformation("Handling {command}", nameof(CreateSettlementCommand));

            var now = dateTimeProvider.UtcNow;
            
            if (!userContext.IsAuthenticated || 
                !userContext.UserId.HasValue || 
                userContext.AccessToken is null)
                return Failure(new Unauthorized("User is not authorized"));

            var getCreatorThreadMembership =
                await threadMemberClient.GetThreadMemberAsync(
                    new GetThreadMemberQuery(request.ThreadId, userContext.UserId.Value),
                    userContext.AccessToken,
                    ct);
            if (getCreatorThreadMembership.IsFailure)
                Failure(getCreatorThreadMembership.Error!);

            var createSettlementResult = Settlement.Create(
                request.ThreadId, 
                request.ThreadCurrencyCode, 
                request.FromThreadMemberId, 
                request.ToThreadMemberId, 
                request.RecordedByThreadMemberId,
                request.Amount, 
                now);
            if (createSettlementResult.IsFailure)
                return Failure(createSettlementResult
                    .ToFailureApplicationResult<SettlementDetailsResponseDto>().Error!);

            var settlement = createSettlementResult.Value!;

            await settlementRepository.CreateSettlementAsync(settlement, ct);
            await unitOfWork.SaveChangesAsync(ct);

            logger.LogInformation(
                "Successfully completed command: {commandName}", 
                nameof(CreateSettlementCommand));

            return ApplicationResult<SettlementDetailsResponseDto>.Success(
                mapper.Map<SettlementDetailsResponseDto>(settlement));
        }

        private ApplicationResult<SettlementDetailsResponseDto> Failure(IApplicationError error)
        {
            logger.LogWarning("===============================================" +
                              "|FAILED TO HANDLE COMMAND: {command}|" +
                              "|REASON: {title} |" +
                              "|DESCRIPTION: {description}|" +
                              "================================================", 
                nameof(CreateSettlementCommand), error.Name, error.Message);
            return ApplicationResult<SettlementDetailsResponseDto>.Failure(error);
        }
    }
}
