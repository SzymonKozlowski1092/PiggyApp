
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Expenses.Api.Models.Expenses;
using PiggyApp.Expenses.Application.Expenses.Commands.CreateExpense;
using PiggyApp.Expenses.Application.Expenses.Commands.ParseExpenseReceipt;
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
        private const int MaxReceiptRequestBytes = ParseExpenseReceiptCommand.MaxReceiptPhotoBytes + 64 * 1024;

        [Authorize]
        [HttpPost("receipt-draft")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaxReceiptRequestBytes + 1024L*1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxReceiptRequestBytes)]
        public async Task<ActionResult<ExpenseReceiptDraftResponseDto>> ParseReceiptAsync(
            [FromRoute] Guid threadId,
            [FromForm] ParseExpenseReceiptRequest request,
            CancellationToken ct)
        {
            var photo = request.ReceiptPhoto;
            if (photo is null || photo.Length == 0 || Request.Form.Files.Count != 1)
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    detail: "Provide exactly one non-empty receipt photo in the receiptPhoto field.",
                    instance: Request.Path);

            if (photo.Length > ParseExpenseReceiptCommand.MaxReceiptPhotoBytes)
                return Problem(
                    statusCode: StatusCodes.Status413PayloadTooLarge,
                    detail: "The receipt photo must not exceed 10 MiB.",
                    instance: Request.Path);

            var isJpeg = string.Equals(photo.ContentType, "image/jpeg", StringComparison.OrdinalIgnoreCase);
            var isPng = string.Equals(photo.ContentType, "image/png", StringComparison.OrdinalIgnoreCase);
            if (!isJpeg && !isPng)
                return UnsupportedReceiptPhoto();

            var bytes = new byte[(int)photo.Length];
            await using (var stream = photo.OpenReadStream())
                await stream.ReadExactlyAsync(bytes.AsMemory(), ct);

            ReadOnlySpan<byte> signature = isJpeg
                ? [0xFF, 0xD8, 0xFF]
                : [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
            if (!bytes.AsSpan().StartsWith(signature))
                return UnsupportedReceiptPhoto();

            var result = await mediator.Send(new ParseExpenseReceiptCommand(threadId, bytes), ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : this.ToProblem<ExpenseReceiptDraftResponseDto>(result.Error!);
        }

        private ObjectResult UnsupportedReceiptPhoto() => Problem(
            statusCode: StatusCodes.Status415UnsupportedMediaType,
            detail: "The receipt photo must be a JPEG or PNG image with a matching content type.",
            instance: Request.Path);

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
