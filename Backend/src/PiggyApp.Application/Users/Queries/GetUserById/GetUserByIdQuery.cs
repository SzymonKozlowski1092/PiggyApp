using MediatR;
using PiggyApp.Application.Users.Dtos;

namespace PiggyApp.Application.Users.Queries.GetUserById
{
    public sealed class GetUserByIdQuery(Guid id) : IRequest<UserDto>
    {
        public Guid Id { get; set; } = id;
    }
}
