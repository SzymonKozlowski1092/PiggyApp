using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Domain.Services;

namespace PiggyApp.Expenses.Application.Expenses.Queries.GetBalances
{
    public sealed class GetBalancesQueryHandler(
        IUserContext userContext,
        IThreadClient threadClient,
        IBalanceCalculator balanceCalculator,
        ILogger<GetBalancesQueryHandler> logger) 
        : IRequestHandler<GetBalancesQuery, ApplicationResult<ThreadBalancesResponseDto>>
    {
        public async Task<ApplicationResult<ThreadBalancesResponseDto>> Handle(
            GetBalancesQuery request, CancellationToken ct)
        {
            logger.LogInformation("Handling {CommandName}", nameof(GetBalancesQuery));

            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue ||
                string.IsNullOrWhiteSpace(userContext.AccessToken))
                return Failure(new Unauthorized("The user is not authenticated."));

            // Threads verifies the caller's current membership before returning participants.
            var participantsResult = await threadClient.GetThreadParticipantsAsync(
                request.ThreadId,
                userContext.AccessToken,
                ct);
            if (participantsResult.IsFailure)
                return Failure(participantsResult.Error!);

            var participants = participantsResult.Data!;
            var balances = (await balanceCalculator.GetThreadBalancesAsync(request.ThreadId, ct))
                .ToDictionary(balance => balance.ThreadMemberId, balance => balance.Balance);
            var participantIds = participants.Members.Select(member => member.ThreadMemberId).ToHashSet();
            var members = participants.Members
                .Select(member => new MemberBalanceResponseDto(
                    member.ThreadMemberId,
                    member.DisplayName,
                    member.ProfileId,
                    member.IsActive,
                    balances.GetValueOrDefault(member.ThreadMemberId)))
                .Where(member => member.IsActive || member.Balance != 0m)
                .ToList();

            // Preserve unsettled amounts even if the participant's identity is no longer available.
            members.AddRange(balances
                .Where(balance => balance.Value != 0m && !participantIds.Contains(balance.Key))
                .Select(balance => new MemberBalanceResponseDto(balance.Key, null, null, false, balance.Value)));

            return ApplicationResult<ThreadBalancesResponseDto>.Success(new ThreadBalancesResponseDto(
                request.ThreadId,
                participants.CurrencyCode,
                members.OrderByDescending(member => member.IsActive)
                    .ThenBy(member => member.DisplayName, StringComparer.Ordinal)
                    .ThenBy(member => member.ThreadMemberId)
                    .ToList()));
        }

        private ApplicationResult<ThreadBalancesResponseDto> Failure(IApplicationError error)
        {
            logger.LogWarning(
                "Failed to handle {CommandName}. Error: {ErrorName}. Description: {ErrorDescription}",
                nameof(GetBalancesQuery),
                error.Name,
                error.Message);
            return ApplicationResult<ThreadBalancesResponseDto>.Failure(error);
        }
    }
}
