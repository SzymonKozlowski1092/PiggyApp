using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.Threads.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.CreateGroup
{
    public sealed record CreateGroupCommand(
        string Name,
        string CurrencyCode,
        int ThreadTypeId) : IRequest<ApplicationResult<ThreadPreviewResponseDto>>;
}
