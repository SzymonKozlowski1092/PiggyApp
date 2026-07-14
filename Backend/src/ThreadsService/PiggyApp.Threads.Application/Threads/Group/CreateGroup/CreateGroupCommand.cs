using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.Threads.Dtos;

namespace PiggyApp.Threads.Application.Threads.Group.CreateGroup
{
    public sealed record CreateGroupCommand(
        string creatorDisplayName,
        string name,
        string currencyCode)
        //Avatar
        : IRequest<ApplicationResult<ThreadDetailsResponseDto>>;
}
