using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Threads.Application.Threads.Dtos;

namespace PiggyApp.Threads.Application.Threads.Commands.Group.CreateGroup
{
    public sealed record CreateGroupCommand(
        string Name,
        string CurrencyCode)
        //Avatar
        : IRequest<ApplicationResult<ThreadDetailsResponseDto>>;
}
