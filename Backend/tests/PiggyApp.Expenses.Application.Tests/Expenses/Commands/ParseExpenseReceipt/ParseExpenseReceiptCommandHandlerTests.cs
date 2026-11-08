using PiggyApp.Shared.Abstractions.Services.Ocr.Models;
using PiggyApp.Shared.Abstractions.Services.Ocr.Services;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.Thread;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Shared.Utils.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Expenses.Commands.ParseExpenseReceipt;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Commands.ParseExpenseReceipt
{
    public sealed class ParseExpenseReceiptCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WithReceipt_PreservesRecognizedValuesAndOrderAfterCheckingThreadAccess()
        {
            var context = new TestContext();
            var date = new DateOnly(2026, 10, 24);
            context.Parser.Receipt = new Receipt(
                [new ReceiptItem("Apples", 4.49m, 0.375m, 12m),
                    new ReceiptItem("Discount", -1m, null, null),
                    new ReceiptItem("Sample", 0m, 1m, 0m)],
                "EUR", date);
            context.Parser.BeforeParse = () => Assert.Equal(1, context.Threads.Calls);
            using var cancellation = new CancellationTokenSource();

            var result = await context.Handler.Handle(context.Request, cancellation.Token);

            Assert.True(result.IsSuccess);
            var draft = Assert.IsType<ExpenseReceiptDraftResponseDto>(result.Data);
            Assert.Equal(context.Request.ThreadId, draft.ThreadId);
            Assert.Null(draft.Name);
            Assert.Equal("EUR", draft.OriginalCurrencyCode);
            Assert.Equal(date, draft.ExpenseDate);
            Assert.True(draft.RequiresReview);
            Assert.Collection(draft.Items,
                item =>
                {
                    Assert.Equal("Apples", item.Name);
                    Assert.Equal(12m, item.UnitCostOriginalCurrency);
                    Assert.Equal(0.375m, item.Quantity);
                    Assert.Equal(4.49m, item.TotalOriginalCurrency);
                    Assert.Equal(0, item.Position);
                },
                item =>
                {
                    Assert.Equal("Discount", item.Name);
                    Assert.Null(item.UnitCostOriginalCurrency);
                    Assert.Null(item.Quantity);
                    Assert.Equal(-1m, item.TotalOriginalCurrency);
                    Assert.Equal(1, item.Position);
                },
                item =>
                {
                    Assert.Equal("Sample", item.Name);
                    Assert.Equal(0m, item.UnitCostOriginalCurrency);
                    Assert.Equal(1m, item.Quantity);
                    Assert.Equal(0m, item.TotalOriginalCurrency);
                    Assert.Equal(2, item.Position);
                });
            Assert.Equal(1, context.Threads.Calls);
            Assert.Equal(context.Request.ThreadId, context.Threads.ThreadId);
            Assert.Equal(context.User.AccessToken, context.Threads.AccessToken);
            Assert.Equal(cancellation.Token, context.Threads.CancellationToken);
            Assert.Equal(1, context.Parser.Calls);
            Assert.Same(context.Request.ReceiptPhoto, context.Parser.ReceiptPhoto);
            Assert.Equal(cancellation.Token, context.Parser.CancellationToken);
        }

        [Fact]
        public async Task Handle_WithMissingOptionalFields_DoesNotInferCurrencyDateQuantityOrUnitPrice()
        {
            var context = new TestContext();
            context.Parser.Receipt = new Receipt(
                [new ReceiptItem("Bread", 8m, null, null)], null, null);

            var result = await context.Handler.Handle(context.Request, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Null(result.Data!.OriginalCurrencyCode);
            Assert.Null(result.Data.ExpenseDate);
            var item = Assert.Single(result.Data.Items);
            Assert.Null(item.Quantity);
            Assert.Null(item.UnitCostOriginalCurrency);
            Assert.Equal(8m, item.TotalOriginalCurrency);
            Assert.True(result.Data.RequiresReview);
        }

        [Fact]
        public async Task Handle_WithPartialReceipt_PreservesKnownValuesAndUnknownAmountsWithoutSubstitutingZero()
        {
            var context = new TestContext();
            context.Parser.Receipt = new Receipt(
                [new ReceiptItem("Milk", 9.98m, 2m, 4.99m),
                    new ReceiptItem("Bread", null, null, null),
                    new ReceiptItem("Sample", 0m, 1m, 0m)],
                "PLN", new DateOnly(2026, 11, 8));

            var result = await context.Handler.Handle(context.Request, CancellationToken.None);

            Assert.True(result.IsSuccess);
            var draft = Assert.IsType<ExpenseReceiptDraftResponseDto>(result.Data);
            Assert.True(draft.RequiresReview);
            Assert.Collection(draft.Items,
                item => Assert.Equal(new ExpenseReceiptItemDraftResponseDto("Milk", 4.99m, 2m, 9.98m, 0), item),
                item =>
                {
                    Assert.Equal("Bread", item.Name);
                    Assert.Null(item.UnitCostOriginalCurrency);
                    Assert.Null(item.Quantity);
                    Assert.Null(item.TotalOriginalCurrency);
                    Assert.Equal(1, item.Position);
                },
                item => Assert.Equal(new ExpenseReceiptItemDraftResponseDto("Sample", 0m, 1m, 0m, 2), item));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WithCompleteReturnedItems_PreservesParserReviewFlag(bool requiresReview)
        {
            var context = new TestContext();
            context.Parser.Receipt = context.Parser.Receipt with { RequiresReview = requiresReview };

            var result = await context.Handler.Handle(context.Request, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal(requiresReview, result.Data!.RequiresReview);
            Assert.Equal(8m, Assert.Single(result.Data.Items).TotalOriginalCurrency);
        }

        [Theory]
        [InlineData(false, true, "token")]
        [InlineData(true, false, "token")]
        [InlineData(true, true, null)]
        [InlineData(true, true, "")]
        [InlineData(true, true, " ")]
        public async Task Handle_WithoutAuthenticatedCaller_ReturnsUnauthorizedBeforeCallingDependencies(
            bool authenticated, bool hasUserId, string? accessToken)
        {
            var context = new TestContext();
            context.User.IsAuthenticated = authenticated;
            context.User.UserId = hasUserId ? Guid.NewGuid() : null;
            context.User.AccessToken = accessToken;

            var result = await context.Handler.Handle(context.Request, CancellationToken.None);

            Assert.IsType<Unauthorized>(result.Error);
            Assert.Null(result.Data);
            Assert.Equal(0, context.Threads.Calls);
            Assert.Equal(0, context.Parser.Calls);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenThreadAccessFails_ForwardsErrorWithoutParsingReceipt(bool unavailable)
        {
            var context = new TestContext();
            IApplicationError error = unavailable
                ? new BadGateway("Threads service unavailable.")
                : new Forbidden("Thread access denied.");
            context.Threads.Error = error;

            var result = await context.Handler.Handle(context.Request, CancellationToken.None);

            Assert.Same(error, result.Error);
            Assert.Null(result.Data);
            Assert.Equal(1, context.Threads.Calls);
            Assert.Equal(0, context.Parser.Calls);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenReceiptParsingFails_ForwardsError(bool unavailable)
        {
            var context = new TestContext();
            IApplicationError error = unavailable
                ? new BadGateway("OCR service unavailable.")
                : new UnprocessableEntity("No recognizable receipt.");
            context.Parser.Error = error;

            var result = await context.Handler.Handle(context.Request, CancellationToken.None);

            Assert.Same(error, result.Error);
            Assert.Null(result.Data);
            Assert.Equal(1, context.Parser.Calls);
        }

        [Fact]
        public async Task Handle_WhenAlreadyCancelled_DoesNotCallDependencies()
        {
            var context = new TestContext();
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => context.Handler.Handle(context.Request, cancellation.Token));

            Assert.Equal(0, context.Threads.Calls);
            Assert.Equal(0, context.Parser.Calls);
        }

        [Fact]
        public async Task Handle_WhenParsingIsCancelled_PropagatesCancellation()
        {
            var context = new TestContext();
            using var cancellation = new CancellationTokenSource();
            context.Parser.BeforeParse = cancellation.Cancel;

            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => context.Handler.Handle(context.Request, cancellation.Token));

            Assert.Equal(1, context.Threads.Calls);
            Assert.Equal(1, context.Parser.Calls);
            Assert.Equal(cancellation.Token, context.Parser.CancellationToken);
        }

        [Fact]
        public async Task Handle_WhenThreadClientConvertsCancellationToFailure_PropagatesCancellationWithoutParsing()
        {
            var context = new TestContext();
            using var cancellation = new CancellationTokenSource();
            var threads = new CancellingThreadClient(cancellation);
            var handler = new ParseExpenseReceiptCommandHandler(context.Parser, threads, context.User);

            var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => handler.Handle(context.Request, cancellation.Token));

            Assert.Equal(cancellation.Token, exception.CancellationToken);
            Assert.Equal(0, context.Parser.Calls);
        }

        private sealed class CancellingThreadClient(CancellationTokenSource cancellation) : IThreadClient
        {
            public Task<ApplicationResult<ThreadPreviewResponseDto>> GetThreadPreviewAsync(
                Guid threadId, string accessToken, CancellationToken ct)
            {
                cancellation.Cancel();
                return Task.FromResult(ApplicationResult<ThreadPreviewResponseDto>.Failure(
                    new BadGateway("Thread request was cancelled.")));
            }

            public Task<ApplicationResult<ThreadDetailsResponseDto>> GetThreadByIdAsync(
                Guid threadId, string accessToken, CancellationToken ct) => throw new NotSupportedException();

            public Task<ApplicationResult<ThreadParticipantsResponseDto>> GetThreadParticipantsAsync(
                Guid threadId, string accessToken, CancellationToken ct) => throw new NotSupportedException();
        }

        private sealed class TestContext
        {
            public ExpenseCommandTestContext.UserContext User { get; } = new();
            public ExpenseCommandTestContext.ThreadClient Threads { get; } = new();
            public ReceiptParser Parser { get; } = new();
            public ParseExpenseReceiptCommand Request { get; } = new(Guid.NewGuid(), [1, 2, 3]);
            public ParseExpenseReceiptCommandHandler Handler => new(Parser, Threads, User);
        }

        private sealed class ReceiptParser : IReceiptParser
        {
            public Receipt Receipt { get; set; } = new([new ReceiptItem("Bread", 8m, 1m, 8m)], "PLN", null);
            public IApplicationError? Error { get; set; }
            public Action? BeforeParse { get; set; }
            public int Calls { get; private set; }
            public byte[]? ReceiptPhoto { get; private set; }
            public CancellationToken CancellationToken { get; private set; }

            public Task<ApplicationResult<Receipt>> ParseReceiptAsync(byte[] receiptPhoto, CancellationToken ct)
            {
                Calls++;
                ReceiptPhoto = receiptPhoto;
                CancellationToken = ct;
                BeforeParse?.Invoke();
                ct.ThrowIfCancellationRequested();
                return Task.FromResult(Error is null
                    ? ApplicationResult<Receipt>.Success(Receipt)
                    : ApplicationResult<Receipt>.Failure(Error));
            }
        }
    }

    public sealed class ParseExpenseReceiptCommandValidatorTests
    {
        [Fact]
        public void Validate_WithEmptyThreadId_RejectsRequest()
        {
            var result = new ParseExpenseReceiptCommandValidator().Validate(
                new ParseExpenseReceiptCommand(Guid.Empty, [1]));

            Assert.Contains(result.Errors, error => error.PropertyName == nameof(ParseExpenseReceiptCommand.ThreadId));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Validate_WithMissingPhoto_RejectsRequest(bool isNull)
        {
            var photo = isNull ? null! : Array.Empty<byte>();

            var result = new ParseExpenseReceiptCommandValidator().Validate(
                new ParseExpenseReceiptCommand(Guid.NewGuid(), photo));

            Assert.Contains(result.Errors, error => error.PropertyName == nameof(ParseExpenseReceiptCommand.ReceiptPhoto));
        }

        [Theory]
        [InlineData(-1, true)]
        [InlineData(0, true)]
        [InlineData(1, false)]
        public void Validate_AtPhotoSizeBoundary_EnforcesMaximum(int additionalBytes, bool expectedValid)
        {
            var request = new ParseExpenseReceiptCommand(Guid.NewGuid(),
                new byte[ParseExpenseReceiptCommand.MaxReceiptPhotoBytes + additionalBytes]);

            var result = new ParseExpenseReceiptCommandValidator().Validate(request);

            Assert.Equal(expectedValid, result.IsValid);
            if (!expectedValid)
                Assert.Contains(result.Errors, error => error.PropertyName == nameof(ParseExpenseReceiptCommand.ReceiptPhoto));
        }
    }
}
