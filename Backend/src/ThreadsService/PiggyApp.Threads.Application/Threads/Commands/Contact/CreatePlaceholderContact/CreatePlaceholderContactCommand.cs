using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.Threads.Dtos;

namespace PiggyApp.Threads.Application.Threads.Commands.Contact.CreatePlaceholderContact
{
    public sealed record CreatePlaceholderContactCommand(
        string contactDisplayName,
        string currencyCode) : IRequest<ApplicationResult<ThreadDetailsResponseDto>>;
}
