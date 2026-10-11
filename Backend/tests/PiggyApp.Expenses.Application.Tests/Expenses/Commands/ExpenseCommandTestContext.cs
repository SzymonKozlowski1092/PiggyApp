using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMemberRole;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadType;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;
using PiggyApp.Backend.Shared.Domain.Constants;
using PiggyApp.Expenses.Application.Abstractions;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Requests;
using PiggyApp.Expenses.Application.Expenses.Commands.CreateExpense;
using PiggyApp.Expenses.Application.Expenses.Commands.UpdateExpense;
using PiggyApp.Expenses.Application.Expenses.Mappers;
using PiggyApp.Expenses.Domain.Constants;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Models.ExpenseItems;
using PiggyApp.Expenses.Domain.Models.Payers;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Domain.ValueObjects;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Commands
{
    internal sealed class ExpenseCommandTestContext
    {
        public static readonly DateTimeOffset Now = new(2026, 9, 24, 12, 0, 0, TimeSpan.Zero);
        public Guid ThreadId { get; } = Guid.NewGuid();
        public Guid MemberId { get; } = Guid.NewGuid();
        public UserContext User { get; } = new();
        public ExpenseRepository Repository { get; } = new();
        public UnitOfWork Work { get; } = new();
        public ThreadClient Threads { get; } = new();
        public ThreadMemberClient Members { get; } = new();
        public ExpenseFactory Factory { get; } = new();
        public AuthorizationService Authorization { get; } = new();
        private IMapper Mapper { get; } = new MapperConfiguration(
            configuration => configuration.AddMaps(typeof(ExpensesMapper).Assembly),
            NullLoggerFactory.Instance).CreateMapper();

        public ExpenseCommandTestContext()
        {
            Members.MemberId = MemberId;
        }

        public CreateExpenseCommandHandler CreateHandler() => new(
            Repository, Threads, Factory, Mapper, new DateTimeProvider(), User, Work,
            NullLogger<CreateExpenseCommandHandler>.Instance);

        public UpdateExpenseCommandHandler UpdateHandler() => new(
            Repository, Work, Members, User, new DateTimeProvider(), Authorization, Mapper,
            NullLogger<UpdateExpenseCommandHandler>.Instance);

        public CreateExpenseCommand CreateRequest() => new(
            "Dinner", "EUR", Now.AddDays(-1), MemberId, ThreadId,
            [new UpdateExpensePayerRequestDto(MemberId, 12.5m)],
            [new UpdateExpenseItemRequest("Dinner", 6.25m, 2m, SplitMethodConstants.EqualId, [MemberId])]);

        public Expense ExistingExpense()
        {
            var expenseResult = Expense.Create("Dinner", CurrencySnapshot.Create("EUR", 2).Value!,
                CurrencySnapshot.Create("PLN", 2).Value!, 4.2m, Now.AddDays(-1), MemberId, ThreadId, Now.AddHours(-1));
            Assert.True(expenseResult.IsSuccess);
            var expense = expenseResult.Value!;
            var update = expense.Update(
                payers: [new CreatePayer(MemberId, 12.5m)],
                items: [new CreateExpenseItem("Dinner", 6.25m, 2m, new EqualSplit([MemberId]))],
                editedAt: Now.AddMinutes(-30));
            Assert.True(update.IsSuccess);
            Repository.Expense = expense;
            return expense;
        }

        internal sealed class UserContext : IUserContext
        {
            public Guid? UserId { get; set; } = Guid.NewGuid();
            public bool IsAuthenticated { get; set; } = true;
            public string Email => "member@example.com";
            public string? AccessToken { get; set; } = "test-access-token";
        }

        private sealed class DateTimeProvider : IDateTimeProvider
        {
            public DateTimeOffset UtcNow => Now;
        }

        internal sealed class UnitOfWork : IUnitOfWork
        {
            public int Calls { get; private set; }
            public CancellationToken CancellationToken { get; private set; }
            public Action? BeforeSave { get; set; }

            public Task SaveChangesAsync(CancellationToken ct = default)
            {
                BeforeSave?.Invoke();
                Calls++;
                CancellationToken = ct;
                return Task.CompletedTask;
            }
        }

        internal sealed class ExpenseRepository : IExpenseRepository
        {
            public Expense? Expense { get; set; }
            public int CreateCalls { get; private set; }
            public int ReadCalls { get; private set; }
            public Guid LastReadId { get; private set; }
            public CancellationToken CancellationToken { get; private set; }
            public Action? BeforeRead { get; set; }

            public Task CreateAsync(Expense expense, CancellationToken ct)
            {
                CreateCalls++;
                Expense = expense;
                CancellationToken = ct;
                return Task.CompletedTask;
            }

            public Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct)
            {
                ReadCalls++;
                LastReadId = id;
                CancellationToken = ct;
                // Simulate loading the reference navigation in the real repository.
                if (Expense is not null)
                {
                    BeforeRead?.Invoke();
                    foreach (var item in Expense.Items)
                        typeof(ExpenseItem).GetProperty(nameof(ExpenseItem.SplitMethod))!.SetValue(item,
                            SplitMethod.CreateSeed(SplitMethodConstants.EqualId, SplitMethodConstants.EqualName, true));
                }
                return Task.FromResult(Expense);
            }

            public Task<IEnumerable<Expense>> GetThreadExpensesAsync(
                Guid threadId, Guid? cursor, int count, SortDirection sortDirection, CancellationToken ct) =>
                throw new NotSupportedException();
        }

        internal sealed class ThreadClient : IThreadClient
        {
            public IApplicationError? Error { get; set; }
            public int Calls { get; private set; }
            public Guid ThreadId { get; private set; }
            public string? AccessToken { get; private set; }
            public CancellationToken CancellationToken { get; private set; }

            public Task<ApplicationResult<ThreadPreviewResponseDto>> GetThreadPreviewAsync(
                Guid threadId, string accessToken, CancellationToken ct)
            {
                Calls++;
                ThreadId = threadId;
                AccessToken = accessToken;
                CancellationToken = ct;
                return Task.FromResult(Error is not null
                    ? ApplicationResult<ThreadPreviewResponseDto>.Failure(Error)
                    : ApplicationResult<ThreadPreviewResponseDto>.Success(new ThreadPreviewResponseDto(
                        threadId, "Holiday", "PLN", new ThreadTypeResponsePreviewDto(1, "group", "Group"), Now)));
            }

            public Task<ApplicationResult<ThreadDetailsResponseDto>> GetThreadByIdAsync(
                Guid threadId, string accessToken, CancellationToken ct) => throw new NotSupportedException();

            public Task<ApplicationResult<ThreadParticipantsResponseDto>> GetThreadParticipantsAsync(
                Guid threadId, string accessToken, CancellationToken ct) => throw new NotSupportedException();
        }

        internal sealed class ThreadMemberClient : IThreadMemberClient
        {
            public Guid MemberId { get; set; }
            public IApplicationError? Error { get; set; }
            public int Calls { get; private set; }
            public GetThreadMemberQuery? Query { get; private set; }

            public Task<ApplicationResult<ThreadMemberResponseDto>> GetThreadMemberAsync(
                GetThreadMemberQuery query, string accessToken, CancellationToken ct = default)
            {
                Calls++;
                Query = query;
                return Task.FromResult(Error is not null
                    ? ApplicationResult<ThreadMemberResponseDto>.Failure(Error)
                    : ApplicationResult<ThreadMemberResponseDto>.Success(new ThreadMemberResponseDto(
                        MemberId, "Member", query.ProfileId, new ThreadMemberRoleResponseDto(1, "Member"), query.ThreadId)));
            }
        }

        internal sealed class ExpenseFactory : IExpenseFactory
        {
            public IApplicationError? Error { get; set; }
            public int Calls { get; private set; }
            public CancellationToken CancellationToken { get; private set; }

            public Task<ApplicationResult<Expense>> CreateAsync(
                string name, string originalCurrencyCode, string threadCurrencyCode, DateTimeOffset expenseDate,
                Guid createdByThreadMemberId, Guid threadId, DateTimeOffset? createdAt = null,
                CancellationToken cancellationToken = default)
            {
                Calls++;
                CancellationToken = cancellationToken;
                if (Error is not null)
                    return Task.FromResult(ApplicationResult<Expense>.Failure(Error));

                var result = Expense.Create(name, CurrencySnapshot.Create(originalCurrencyCode, 2).Value!,
                    CurrencySnapshot.Create(threadCurrencyCode, 2).Value!, 4.2m, expenseDate,
                    createdByThreadMemberId, threadId, createdAt);
                return Task.FromResult(result.IsSuccess
                    ? ApplicationResult<Expense>.Success(result.Value!)
                    : result.ToFailureApplicationResult());
            }
        }

        internal sealed class AuthorizationService : IExpenseAuthorizationService
        {
            public bool Allowed { get; set; } = true;
            public int Calls { get; private set; }
            public Guid MemberId { get; private set; }

            public bool CanUserModifyExpense(Expense expense, Guid threadMemberId)
            {
                Calls++;
                MemberId = threadMemberId;
                return Allowed;
            }
        }
    }
}
