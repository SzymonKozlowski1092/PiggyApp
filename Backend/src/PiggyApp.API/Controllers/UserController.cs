using MediatR;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Application.Users.Dtos;
using PiggyApp.Application.Users.Queries.GetUserById;

namespace PiggyApp.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{userId}", Name = "GetUserById")]
        public async Task<ActionResult<UserDto>> GetUserById([FromRoute] Guid userId) 
        {
            var userDto = await mediator.Send(new GetUserByIdQuery(userId));
            return userDto is null ? NotFound($"User with id {userId} not found") : Ok(userDto);
        }
    }
}
