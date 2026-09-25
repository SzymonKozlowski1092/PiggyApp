using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMemberRole;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementById;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Settlements.Queries.GetSettlementById
{
    public sealed class GetSettlementByIdQueryHandlerTests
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

            var result = await context.CreateByIdHandler().Handle(
                new GetSettlementByIdQuery(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.IsType<Unauthorized>(result.Error);
            Assert.Equal(0, context.Members.Calls);
            Assert.Equal(0, context.Repository.GetByIdCalls);
            Assert.Equal(0, context.Repository.GetThreadSettlementsCalls);
        }

        [Fact]
        public async Task Handle_WhenSettlementDoesNotExist_ReturnsNotFoundWithoutCheckingMembership()
        {
            var context = new SettlementQueryTestContext();
            var request = new GetSettlementByIdQuery(Guid.NewGuid(), Guid.NewGuid());
            using var cancellation = new CancellationTokenSource();

            var result = await context.CreateByIdHandler().Handle(request, cancellation.Token);

            Assert.True(result.IsFailure);
            Assert.IsType<NotFound>(result.Error);
            Assert.Null(result.Data);
            Assert.Equal(0, context.Members.Calls);
            Assert.Equal(1, context.Repository.GetByIdCalls);
            Assert.Equal(request.SettlementId, context.Repository.SettlementId);
            Assert.Equal(cancellation.Token, context.Repository.CancellationToken);
        }

        [Fact]
        public async Task Handle_WhenSettlementBelongsToAnotherThread_ReturnsNotFoundWithoutCheckingMembership()
        {
            var context = new SettlementQueryTestContext();
            var settlement = SettlementQueryTestContext.CreateSettlement(Guid.NewGuid());
            var request = new GetSettlementByIdQuery(Guid.NewGuid(), settlement.Id);
            context.Repository.Settlement = settlement;
            context.Members.Result = ApplicationResult<ThreadMemberResponseDto>.Success(new ThreadMemberResponseDto(
                Guid.NewGuid(), "Reader", context.User.UserId!.Value,
                new ThreadMemberRoleResponseDto(1, "Member"), request.ThreadId));

            var result = await context.CreateByIdHandler().Handle(request, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.IsType<NotFound>(result.Error);
            Assert.Null(result.Data);
            Assert.Equal(1, context.Repository.GetByIdCalls);
            Assert.Equal(settlement.Id, context.Repository.SettlementId);
            Assert.Equal(0, context.Members.Calls);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenMembershipFails_PreservesError(bool serviceUnavailable)
        {
            IApplicationError error = serviceUnavailable
                ? new BadGateway("The thread service is unavailable.")
                : new Forbidden("The user is not a member of this thread.");
            var context = new SettlementQueryTestContext();
            var settlement = SettlementQueryTestContext.CreateSettlement(Guid.NewGuid());
            context.Repository.Settlement = settlement;
            context.Members.Result = ApplicationResult<ThreadMemberResponseDto>.Failure(error);

            var result = await context.CreateByIdHandler().Handle(
                new GetSettlementByIdQuery(settlement.ThreadId, settlement.Id), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Same(error, result.Error);
            Assert.Null(result.Data);
            Assert.Equal(1, context.Repository.GetByIdCalls);
            Assert.Equal(1, context.Members.Calls);
            Assert.Equal(new GetThreadMemberQuery(settlement.ThreadId, context.User.UserId!.Value), context.Members.Query);
        }

        [Fact]
        public async Task Handle_ForMemberOfSettlementThread_ReturnsMappedSettlementAndForwardsCancellation()
        {
            var context = new SettlementQueryTestContext();
            var settlement = SettlementQueryTestContext.CreateSettlement(Guid.NewGuid());
            context.Repository.Settlement = settlement;
            context.Members.Result = ApplicationResult<ThreadMemberResponseDto>.Success(new ThreadMemberResponseDto(
                Guid.NewGuid(), "Reader", context.User.UserId!.Value,
                new ThreadMemberRoleResponseDto(1, "Member"), settlement.ThreadId));
            using var cancellation = new CancellationTokenSource();

            var result = await context.CreateByIdHandler().Handle(
                new GetSettlementByIdQuery(settlement.ThreadId, settlement.Id), cancellation.Token);

            Assert.True(result.IsSuccess);
            Assert.Equal(SettlementQueryTestContext.ToExpectedDetails(settlement), result.Data);
            Assert.Equal(1, context.Repository.GetByIdCalls);
            Assert.Equal(settlement.Id, context.Repository.SettlementId);
            Assert.Equal(cancellation.Token, context.Repository.CancellationToken);
            Assert.Equal(1, context.Members.Calls);
            Assert.Equal(new GetThreadMemberQuery(settlement.ThreadId, context.User.UserId!.Value), context.Members.Query);
            Assert.Equal(context.User.AccessToken, context.Members.AccessToken);
            Assert.Equal(cancellation.Token, context.Members.CancellationToken);
        }
    }
}
