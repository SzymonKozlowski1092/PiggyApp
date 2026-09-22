using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;

namespace PiggyApp.Expenses.Application.Settlements.Commands.CreateSettlement
{
    public sealed record CreateSettlementCommand(
        Guid ThreadId,
        Guid FromThreadMemberId,
        Guid ToThreadMemberId,
        Guid RecordedByThreadMemberId,
        string ThreadCurrencyCode,
        decimal Amount) : IRequest<ApplicationResult<SettlementDetailsResponseDto>>;
}
