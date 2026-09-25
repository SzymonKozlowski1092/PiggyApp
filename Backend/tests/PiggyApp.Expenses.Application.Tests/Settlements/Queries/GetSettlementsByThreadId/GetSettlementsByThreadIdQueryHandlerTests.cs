using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementsByThreadId;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Settlements.Queries.GetSettlementsByThreadId
{
    public sealed class GetSettlementsByThreadIdQueryHandlerTests
    {
        [Theory]
        [InlineData(false, true, true)]
        [InlineData(true, false, true)]
        [InlineData(false, false, true)]
        [InlineData(true, true, false)]
        public async Task Handle_WithoutAuthenticatedUser_ReturnsUnauthorizedWithoutAccessingDependencies(
            bool isAuthenticated, bool hasUserId, bool hasAccessToken)
        {
            var context = new SettlementQueryTestContext
            {
                User = new SettlementQueryTestContext.UserContext(
                    isAuthenticated, hasUserId ? Guid.NewGuid() : null, hasAccessToken ? "test-access-token" : null)
            };

            var result = await context.CreateByThreadIdHandler().Handle(
                new GetSettlementsByThreadIdQuery(Guid.NewGuid()), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.IsType<Unauthorized>(result.Error);
            Assert.Equal(0, context.Members.Calls);
            Assert.Equal(0, context.Repository.GetByIdCalls);
            Assert.Equal(0, context.Repository.GetThreadSettlementsCalls);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenMembershipFails_PreservesErrorWithoutReadingSettlements(bool serviceUnavailable)
        {
            IApplicationError error = serviceUnavailable
                ? new BadGateway("The thread service is unavailable.")
                : new Forbidden("The user is not a member of this thread.");
            var context = new SettlementQueryTestContext();
            context.Members.Result = ApplicationResult<ThreadMemberResponseDto>.Failure(error);

            var result = await context.CreateByThreadIdHandler().Handle(
                new GetSettlementsByThreadIdQuery(Guid.NewGuid()), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Same(error, result.Error);
            Assert.Equal(1, context.Members.Calls);
            Assert.Equal(0, context.Repository.GetByIdCalls);
            Assert.Equal(0, context.Repository.GetThreadSettlementsCalls);
        }

        [Theory]
        [InlineData(SortDirection.Ascending, true, true)]
        [InlineData(SortDirection.Descending, false, false)]
        public async Task Handle_ForThreadMember_ForwardsParametersAndMapsSettlementsInRepositoryOrder(
            SortDirection direction, bool hasCursor, bool hasThreadMemberId)
        {
            var context = new SettlementQueryTestContext();
            var request = new GetSettlementsByThreadIdQuery(
                Guid.NewGuid(), hasCursor ? Guid.NewGuid() : null, 7, direction,
                hasThreadMemberId ? Guid.NewGuid() : null);
            var settlements = new[]
            {
                SettlementQueryTestContext.CreateSettlement(request.ThreadId, "PLN", 125.5m),
                SettlementQueryTestContext.CreateSettlement(request.ThreadId, "EUR", 23.75m)
            };
            context.Repository.Settlements = settlements;
            using var cancellation = new CancellationTokenSource();

            var result = await context.CreateByThreadIdHandler().Handle(request, cancellation.Token);

            Assert.True(result.IsSuccess);
            Assert.Equal(settlements.Select(SettlementQueryTestContext.ToExpectedDetails), result.Data!);
            Assert.Equal(1, context.Members.Calls);
            Assert.Equal(new GetThreadMemberQuery(request.ThreadId, context.User.UserId!.Value), context.Members.Query);
            Assert.Equal(context.User.AccessToken, context.Members.AccessToken);
            Assert.Equal(cancellation.Token, context.Members.CancellationToken);
            Assert.Equal(1, context.Repository.GetThreadSettlementsCalls);
            Assert.Equal(request, context.Repository.Query);
            Assert.Equal(cancellation.Token, context.Repository.CancellationToken);
        }

        [Fact]
        public async Task Handle_WhenThreadHasNoSettlements_ReturnsSuccessfulEmptyList()
        {
            var context = new SettlementQueryTestContext();

            var result = await context.CreateByThreadIdHandler().Handle(
                new GetSettlementsByThreadIdQuery(Guid.NewGuid()), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);
            Assert.Equal(1, context.Repository.GetThreadSettlementsCalls);
        }
    }
}
