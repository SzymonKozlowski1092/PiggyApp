using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Application.Authentication.Commands.RegisterUser;

namespace PiggyApp.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [Authorize]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody]RegisterUserCommand registerUser)
        {
            var newUserId = await mediator.Send(registerUser);
            return CreatedAtRoute("GetUserById", new { userId = newUserId }, null);
        }
    }
}
