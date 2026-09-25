using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Application.Expenses.Queries.GetBalances;

namespace PiggyApp.Expenses.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/threads/{threadId:guid}/balances")]
public sealed class BalancesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ThreadBalancesResponseDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ThreadBalancesResponseDto>> GetBalances(
        [FromRoute] Guid threadId,
        CancellationToken ct)
    {
        var result = await mediator.Send(new GetBalancesQuery(threadId), ct);
        return result.IsSuccess
            ? Ok(result.Data)
            : this.ToProblem<ThreadBalancesResponseDto>(result.Error!);
    }
}
