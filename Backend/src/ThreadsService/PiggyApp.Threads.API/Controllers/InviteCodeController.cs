using Microsoft.AspNetCore.Mvc;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/{threadId:guid}/invite-codes")]
    public class InviteCodeController : ControllerBase
    {
    }
}
