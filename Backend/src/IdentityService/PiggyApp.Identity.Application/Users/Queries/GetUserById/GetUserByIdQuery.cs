using MediatR;
using PiggyApp.Identity.Application.Common.Results;
using PiggyApp.Identity.Application.Users.Dtos;

namespace PiggyApp.Identity.Application.Users.Queries.GetUserById
{
    public sealed class GetUserByIdQuery(Guid id) : IRequest<CommandResult<UserDto?>>
    {
        public Guid Id { get; set; } = id;
    }
}
