using MediatR;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Threads.Application.Threads.Contacts.Commands.ChangeContactName
{
    public sealed record ChangeContactNameCommand(
        Guid ContactThreadId,
        string? Name) : IRequest<ApplicationResult>;
}
