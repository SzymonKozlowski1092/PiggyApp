using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.CreateGroup
{
    public sealed record CreateGroupCommand(
        string Name,
        string CurrencyCode,
        string? AvatarUrl = null) : IRequest<ApplicationResult<GroupThreadPreviewResponseDto>>;
}
