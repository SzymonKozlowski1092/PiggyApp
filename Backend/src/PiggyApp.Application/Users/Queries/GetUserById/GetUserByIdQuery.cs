using MediatR;
using PiggyApp.Application.Common.Results;
using PiggyApp.Application.Users.Dtos;

namespace PiggyApp.Application.Users.Queries.GetUserById
{
    public sealed class GetUserByIdQuery(Guid id) : IRequest<CommandResult<UserDto?>>
    {
        public Guid Id { get; set; } = id;
    }
}
