using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Threads.Application.Threads.Dtos;

namespace PiggyApp.Threads.Application.Threads.Commands.Contact.CreateUserContact
{
    public sealed record CreateUserContactCommand(
        Guid ContactProfileId,
        string CurrencyCode) : IRequest<ApplicationResult<ThreadDetailsResponseDto>>;
}
