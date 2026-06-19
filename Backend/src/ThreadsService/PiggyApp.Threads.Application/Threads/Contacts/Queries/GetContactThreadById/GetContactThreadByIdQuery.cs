using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.Threads.Contacts.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Contacts.Queries.GetContactThreadById
{
    public sealed record GetContactThreadByIdQuery(
        Guid ContactThreadId) : IRequest<ApplicationResult<ContactThreadResponseDto>>;
}
