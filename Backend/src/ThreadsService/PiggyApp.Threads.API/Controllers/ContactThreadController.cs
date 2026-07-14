using MediatR;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.Threads.Contact.CreatePlaceholderContact;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/contacts")]
    public class ContactThreadController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreatePlaceholderContact(
            [FromBody] CreatePlaceholderContactCommand request,
            CancellationToken cancellationToken)
        {
            var createResult = await mediator.Send(request, cancellationToken);
            return createResult.IsSuccess
                ? Ok(createResult.Data)
                : this.ToProblem(createResult.Error!);
        }
    }
}
