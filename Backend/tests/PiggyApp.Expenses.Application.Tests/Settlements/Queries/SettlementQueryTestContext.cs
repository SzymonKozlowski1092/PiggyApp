using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMemberRole;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Application.Settlements;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;
using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementById;
using PiggyApp.Expenses.Application.Settlements.Queries.GetSettlementsByThreadId;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Repositories;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Settlements.Queries
{
    internal sealed class SettlementQueryTestContext
    {
        public UserContext User { get; init; } = new(true, Guid.NewGuid());
        public ThreadMemberClient Members { get; } = new();
        public SettlementRepository Repository { get; } = new();

        public GetSettlementByIdQueryHandler CreateByIdHandler() => new(
            User, Members, Repository, CreateMapper(), NullLogger<GetSettlementByIdQueryHandler>.Instance);

        public GetSettlementsByThreadIdQueryHandler CreateByThreadIdHandler() => new(
            User, Members, Repository, CreateMapper(), NullLogger<GetSettlementsByThreadIdQueryHandler>.Instance);

        public static Settlement CreateSettlement(Guid threadId, string currencyCode = "PLN", decimal amount = 125.5m)
        {
            var fromMemberId = Guid.NewGuid();
            var result = Settlement.Create(threadId, currencyCode, fromMemberId, Guid.NewGuid(), fromMemberId,
                amount, new DateTimeOffset(2026, 9, 24, 12, 0, 0, TimeSpan.Zero));
            Assert.True(result.IsSuccess);
            return result.Value!;
        }

        public static SettlementResponseDto ToExpectedDetails(Settlement settlement) => new(
            settlement.Id, settlement.ThreadId, settlement.ThreadCurrencyCode.Value,
            settlement.FromThreadMemberId, settlement.ToThreadMemberId, settlement.RecordedByThreadMemberId,
            settlement.AmountThreadCurrency.Value, settlement.CreatedAt);

        private static IMapper CreateMapper() => new MapperConfiguration(
            configuration => configuration.AddMaps(typeof(SettlementMapper).Assembly), NullLoggerFactory.Instance).CreateMapper();

        internal sealed class UserContext(bool isAuthenticated, Guid? userId, string? accessToken = "test-access-token")
            : IUserContext
        {
            public Guid? UserId => userId;
            public bool IsAuthenticated => isAuthenticated;
            public string Email => "member@example.com";
            public string? AccessToken => accessToken;
        }

        internal sealed class ThreadMemberClient : IThreadMemberClient
        {
            public ApplicationResult<ThreadMemberResponseDto> Result { get; set; } =
                ApplicationResult<ThreadMemberResponseDto>.Success(new ThreadMemberResponseDto(
                    Guid.NewGuid(), "Member", Guid.NewGuid(), new ThreadMemberRoleResponseDto(1, "Member"), Guid.NewGuid()));
            public int Calls { get; private set; }
            public GetThreadMemberQuery? Query { get; private set; }
            public string? AccessToken { get; private set; }
            public CancellationToken CancellationToken { get; private set; }

            public Task<ApplicationResult<ThreadMemberResponseDto>> GetThreadMemberAsync(
                GetThreadMemberQuery query, string accessToken, CancellationToken ct = default)
            {
                Calls++;
                Query = query;
                AccessToken = accessToken;
                CancellationToken = ct;
                return Task.FromResult(Result);
            }
        }

        internal sealed class SettlementRepository : ISettlementRepository
        {
            public Settlement? Settlement { get; set; }
            public IEnumerable<Settlement> Settlements { get; set; } = [];
            public int GetByIdCalls { get; private set; }
            public int GetThreadSettlementsCalls { get; private set; }
            public Guid? SettlementId { get; private set; }
            public GetSettlementsByThreadIdQuery? Query { get; private set; }
            public CancellationToken CancellationToken { get; private set; }

            public Task<Settlement?> GetByIdAsync(Guid id, CancellationToken ct)
            {
                GetByIdCalls++;
                SettlementId = id;
                CancellationToken = ct;
                return Task.FromResult(Settlement);
            }

            public Task<IEnumerable<Settlement>> GetThreadSettlementsAsync(
                Guid threadId, Guid? cursor, int count, SortDirection sortDirection, Guid? threadMemberId, CancellationToken ct)
            {
                GetThreadSettlementsCalls++;
                Query = new GetSettlementsByThreadIdQuery(threadId, cursor, count, sortDirection, threadMemberId);
                CancellationToken = ct;
                return Task.FromResult(Settlements);
            }

            public Task CreateSettlementAsync(Settlement settlement, CancellationToken ct) => throw new NotSupportedException();
        }
    }
}
