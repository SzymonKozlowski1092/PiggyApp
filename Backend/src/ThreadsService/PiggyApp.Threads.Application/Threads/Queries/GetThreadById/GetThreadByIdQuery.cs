using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Threads.Application.Threads.Dtos;

namespace PiggyApp.Threads.Application.Threads.Queries.GetThreadById
{
    public sealed record GetThreadByIdQuery(Guid ThreadId)
        : IRequest<ApplicationResult<ThreadDetailsResponseDto>>;
}
