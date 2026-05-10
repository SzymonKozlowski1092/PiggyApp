using MediatR;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Identity.API.Extensions;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Identity.Application.Users.Dtos;
using PiggyApp.Identity.Application.Users.Queries.GetUserById;

namespace PiggyApp.Identity.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{userId}", Name = "GetUserById")]
        public async Task<ActionResult<UserDto>> GetUserById([FromRoute] Guid userId) 
        {
            var commandResult = await mediator.Send(new GetUserByIdQuery(userId));
            return commandResult.IsSuccess ? 
                Ok(commandResult.Data) : 
                this.ToProblem<UserDto>(commandResult.Error!);
        }
    }
}
