using MediatR;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Expenses.Api.Models.Settlements;
using PiggyApp.Expenses.Application.Settlements.Commands.CreateSettlement;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;
using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementById;
using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementsByThreadId;

namespace PiggyApp.Expenses.Api.Controllers
{
    [ApiController]
    [Route("api/threads/{threadId:guid}/settlements")]
    public class SettlementController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{settlementId:guid}")]
        public async Task<ActionResult<SettlementResponseDto>> GetById(
            [FromRoute]Guid threadId,
            [FromRoute]Guid settlementId, 
            CancellationToken ct)
        {
            var result = await mediator.Send(new GetSettlementByIdQuery(threadId, settlementId), ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : this.ToProblem<SettlementResponseDto>(result.Error!);
        }

        [HttpGet]
        public async Task<ActionResult<List<SettlementResponseDto>>> GetThreadSettlementsAsync(
            [FromRoute] Guid threadId,
            [FromQuery] GetThreadSettlementsRequestQuery query,
            CancellationToken ct)
        {
            var result = await mediator.Send(
                new GetSettlementsByThreadIdQuery(
                    threadId,
                    query.Cursor,
                    query.Count,
                    query.SortDirection,
                    query.ThreadMemberId), ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : this.ToProblem<List<SettlementResponseDto>>(result.Error!);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(
            [FromRoute] Guid threadId,
            [FromBody] CreateSettlmentRequest request, CancellationToken ct)
        {
            var result = await mediator.Send(new CreateSettlementCommand(
                threadId, 
                request.FromThreadMemberId, 
                request.ToThreadMemberId, 
                request.RecordedByThreadMemberId, 
                request.Amount), ct);
            return result.IsSuccess
                ? CreatedAtAction(
                    nameof(GetById),
                    new { threadId = result.Data!.ThreadId, settlementId = result.Data.Id },
                    result.Data)
                : this.ToProblem(result.Error!);
        }
    }
}
