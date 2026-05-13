using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Identity.Application.Users.Dtos;

namespace PiggyApp.Identity.Application.Users.Queries.GetUserById
{
    public sealed class GetUserByIdQuery(Guid id) : IRequest<ApplicationResult<UserDto?>>
    {
        public Guid Id { get; set; } = id;
    }
}
