using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Groups.Queries.GetGroupById
{
    public sealed record GetGroupByIdQuery(
        Guid ThreadId) : IRequest<ApplicationResult<GroupThreadResponseDto>>;
}
