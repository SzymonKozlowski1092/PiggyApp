
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Expenses.Api.Models.Expenses;
using PiggyApp.Expenses.Application.Expenses.Commands.CreateExpense;
using PiggyApp.Expenses.Application.Expenses.Commands.UpdateExpense;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Application.Expenses.Queries.GetExpenseById;
using PiggyApp.Expenses.Application.Expenses.Queries.GetExpensesByThreadId;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Api.Controllers
{
    [ApiController]
    [Route("api/threads/{threadId:guid}/expenses")]
    public class ExpensesController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{expenseId:guid}")]
        public async Task<ActionResult<ExpenseDetailsResponseDto>> GetById(
            [FromRoute] Guid threadId,
            [FromRoute] Guid expenseId,
            CancellationToken ct)
        {
            var result = await mediator.Send(new GetExpenseByIdQuery(threadId, expenseId), ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : this.ToProblem<ExpenseDetailsResponseDto>(result.Error!);
        }

        [HttpGet]
        public async Task<ActionResult<List<ExpensePreviewResponseDto>>> GetThreadExpensesAsync(
            [FromRoute] Guid threadId,
            [FromQuery] GetThreadExpensesRequestQuery query,
            CancellationToken ct)
        {
            var result = await mediator.Send(
                new GetExpensesByThreadIdQuery(
                    threadId,
                    query.Cursor,
                    query.Count,
                    query.SortDirection), ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : this.ToProblem<List<ExpensePreviewResponseDto>>(result.Error!);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(
            [FromRoute] Guid threadId,
            [FromBody] CreateExpenseRequestDto requestBody,
            CancellationToken ct)
        {
            var result = await mediator.Send(new CreateExpenseCommand(
                requestBody.Name,
                requestBody.OriginalCurrencyCode,
                requestBody.ExpenseDate,
                requestBody.CreatedByThreadMemberId,
                threadId,
                requestBody.Payers,
                requestBody.Items), ct);
            return result.IsSuccess
                ? CreatedAtAction(
                    nameof(GetById),
                    new {
                        threadId = result.Data!.ThreadId,
                        expenseId = result.Data.Id
                    },
                    result.Data)
                : this.ToProblem(result.Error!);
        }

        [HttpPatch("{expenseId:guid}")]
        public async Task<ActionResult<ExpenseDetailsResponseDto>> PatchAsync(
            [FromRoute] Guid threadId,
            [FromRoute] Guid expenseId,
            [FromBody] ExpensePatchRequestDto requestBody,
            CancellationToken ct)
        {
            var result = await mediator.Send(new UpdateExpenseCommand(
                threadId,
                expenseId,
                requestBody.Name,
                requestBody.Payers,
                requestBody.Items), ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : this.ToProblem<ExpenseDetailsResponseDto>(result.Error!);
        }
    }
}
