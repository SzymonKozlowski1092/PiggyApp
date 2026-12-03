using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;
using PiggyApp.Frontend.Application.Expenses.Settlements;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Expenses.Responses;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;
using PiggyApp.Frontend.Presentation.ViewModels.Threads;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;
using PiggyApp.Frontend.Infrastructure.Extensions;

internal static class SettlementPlanChecks
{
    public static async Task<int> RunAsync()
    {
        var passed = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException(name);
            Console.WriteLine($"PASS {name}");
            passed++;
        }

        var counterexample = Snapshot(-4m, -3m, -3m, 4m, 6m);
        var optimal = SettlementPlanCalculator.Calculate(counterexample);
        Check(optimal.Status == SettlementPlanStatus.Optimal && optimal.Transfers.Count == 3 &&
              LargestFirstTransferCount(counterexample.Members.Select(member => member.Balance)) == 4,
            "Settlement planning finds three transfers where largest-first greedy needs four");
        AssertConservation(counterexample, optimal);

        var noOppositePairs = Snapshot(-9m, -8m, -7m, 15m, 5m, 4m);
        var searchedPlan = SettlementPlanCalculator.Calculate(noOppositePairs);
        Check(searchedPlan.Status == SettlementPlanStatus.Optimal && searchedPlan.Transfers.Count == 4 &&
              LargestFirstTransferCount(noOppositePairs.Members.Select(member => member.Balance)) == 5,
            "Exact subset search improves a greedy plan even when there are no opposite balance pairs");
        AssertConservation(noOppositePairs, searchedPlan);

        var exhaustiveCases = 0;
        for (var a = -2; a <= 2; a++)
        for (var b = -2; b <= 2; b++)
        for (var c = -2; c <= 2; c++)
        for (var d = -2; d <= 2; d++)
        {
            decimal[] balances = [a, b, c, d, -(a + b + c + d)];
            AssertOptimal(balances);
            exhaustiveCases++;
        }
        Check(exhaustiveCases == 625,
            "Settlement minimum matches an independent partition oracle for 625 exhaustive balance vectors");

        var random = new Random(20260927);
        for (var trial = 0; trial < 120; trial++)
        {
            var balances = new decimal[random.Next(2, 9)];
            for (var i = 0; i < balances.Length - 1; i++) balances[i] = random.Next(-12, 13);
            balances[^1] = -balances.Sum();
            AssertOptimal(balances);
        }
        Check(true, "Settlement minimum and conservation match the oracle for 120 seeded random groups");

        var originalCulture = CultureInfo.CurrentCulture;
        var originalUiCulture = CultureInfo.CurrentUICulture;
        try
        {
            var permutationsChecked = 0;
            foreach (var culture in new[] { "pl-PL", "en-US", "tr-TR", "sv-SE", "ar-SA" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
                foreach (var permutation in Permutations(counterexample.Members.ToArray()))
                {
                    var shuffled = counterexample with { Members = permutation.ToList() };
                    var actual = SettlementPlanCalculator.Calculate(shuffled);
                    if (actual.Status != optimal.Status || !actual.Transfers.SequenceEqual(optimal.Transfers))
                        throw new InvalidOperationException($"Settlement changes with input order or culture {culture}.");
                    permutationsChecked++;
                }
            }
            Check(permutationsChecked == 600,
                "All 120 input permutations produce identical ordered transfers across five cultures");
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUiCulture;
        }

        var renamed = counterexample with
        {
            ThreadId = MemberId(999),
            Members = counterexample.Members.Select((member, i) => member with
            {
                DisplayName = i % 2 == 0 ? null : "Ta sama nazwa",
                ProfileId = i % 2 == 0 ? null : MemberId(100),
                IsActive = i % 2 == 0
            }).Reverse().ToList()
        };
        var renamedPlan = SettlementPlanCalculator.Calculate(renamed);
        Check(renamedPlan.Transfers.SequenceEqual(optimal.Transfers),
            "Names, account identity, inactive membership and thread identity do not alter settlement transfers");
        AssertConservation(renamed, renamedPlan);

        var exactFraction = Snapshot(-1.0000000000000000000000000001m, 1m, 0.0000000000000000000000000001m);
        var fractionPlan = SettlementPlanCalculator.Calculate(exactFraction);
        Check(fractionPlan.Status == SettlementPlanStatus.Optimal && fractionPlan.Transfers.Count == 2 &&
              fractionPlan.Transfers.Any(transfer => transfer.Amount == 0.0000000000000000000000000001m),
            "Settlement preserves all decimal digits without rounding away a nonzero balance");
        AssertConservation(exactFraction, fractionPlan);

        var overflowingIntermediateSum = Snapshot(-decimal.MaxValue, -1m, decimal.MaxValue, 1m);
        var largeAmountPlan = SettlementPlanCalculator.Calculate(overflowingIntermediateSum);
        Check(largeAmountPlan.Status == SettlementPlanStatus.Optimal && largeAmountPlan.Transfers.Count == 2,
            "Valid decimal balances are supported even when a decimal running total would overflow");
        AssertConservation(overflowingIntermediateSum, largeAmountPlan);

        var originalMembers = counterexample.Members.ToArray();
        _ = SettlementPlanCalculator.Calculate(counterexample);
        Check(counterexample.Members.SequenceEqual(originalMembers),
            "Settlement calculation leaves the source balances and member order unchanged");

        Check(SettlementPlanCalculator.Calculate(Snapshot()).Transfers.Count == 0 &&
              SettlementPlanCalculator.Calculate(Snapshot(0m, 0m)).Status == SettlementPlanStatus.Optimal &&
              SettlementPlanCalculator.Calculate(Snapshot(0m, 0m)).Transfers.Count == 0,
            "Empty groups and groups with only zero balances have an optimal empty plan");

        var invalid = new ThreadBalancesResponseDto?[]
        {
            null,
            counterexample with { Members = null! },
            counterexample with { Members = [null!] },
            counterexample with { CurrencyCode = " " },
            Snapshot(-1m, 0.99m),
            Snapshot(0.0000000000000000000000000001m),
            counterexample with { Members = [counterexample.Members[0], counterexample.Members[0]] },
            counterexample with { Members = [new(Guid.Empty, "Missing identity", null, true, 0m)] }
        };
        Check(invalid.All(snapshot => SettlementPlanCalculator.Calculate(snapshot) is
                { Status: SettlementPlanStatus.InvalidBalances, Transfers.Count: 0 }),
            "Missing, duplicate, unidentified and nonconserving balances cannot produce a settlement plan");

        using (var cancellation = new CancellationTokenSource())
        {
            cancellation.Cancel();
            var cancelled = false;
            try { SettlementPlanCalculator.Calculate(counterexample, cancellation.Token); }
            catch (OperationCanceledException) { cancelled = true; }
            Check(cancelled, "Settlement calculation honors cancellation before computation");
        }

        var reducible = Snapshot(Enumerable.Repeat(-5m, 15).Concat(Enumerable.Repeat(5m, 15)).ToArray());
        var reduciblePlan = SettlementPlanCalculator.Calculate(reducible);
        Check(reduciblePlan.Status == SettlementPlanStatus.Optimal && reduciblePlan.Transfers.Count == 15,
            "A large group with exact matching balances remains provably optimal");
        AssertConservation(reducible, reduciblePlan);

        var fallback = Snapshot(Enumerable.Repeat(-2m, 15).Concat(Enumerable.Repeat(3m, 10)).ToArray());
        var fallbackPlan = SettlementPlanCalculator.Calculate(fallback);
        Check(fallbackPlan.Status == SettlementPlanStatus.Simplified &&
              fallbackPlan.Transfers.SequenceEqual(SettlementPlanCalculator.Calculate(fallback with
              {
                  Members = fallback.Members.AsEnumerable().Reverse().ToList()
              }).Transfers),
            "Large unresolved groups produce a deterministic plan without claiming an unproven minimum");
        AssertConservation(fallback, fallbackPlan);

        var lowerBound = Snapshot(Enumerable.Repeat(-1m, 22).Append(22m).ToArray());
        var lowerBoundPlan = SettlementPlanCalculator.Calculate(lowerBound);
        Check(lowerBoundPlan.Status == SettlementPlanStatus.Optimal && lowerBoundPlan.Transfers.Count == 22,
            "A large plan that meets the debtor-creditor lower bound is correctly recognized as optimal");
        AssertConservation(lowerBound, lowerBoundPlan);

        await RunViewModelChecksAsync(Check);
        await RunGroupIntegrationChecksAsync(Check);
        return passed;
    }

    private static async Task RunViewModelChecksAsync(Action<bool, string> check)
    {
        var boundary = new GroupBoundary();
        var session = new Session();
        var navigation = new Navigation();
        using var provider = CreateProvider(boundary, session);
        GroupSettlementPlanViewModel Preview() => new(provider.GetRequiredService<IMediator>(), session, navigation);
        var parameter = new ThreadNavigationParameter(boundary.ThreadId, "Grupa", false);
        var viewModel = Preview();
        check(!viewModel.CanRefresh && !viewModel.HasPlan,
            "Personal settlement preview remains unavailable before receiving its group");

        var commonSnapshot = Snapshot(-9m, -8m, -7m, 15m, 5m, 4m);
        var commonPlan = SettlementPlanCalculator.Calculate(commonSnapshot);
        var outgoingUnion = new List<SettlementTransfer>();
        var incomingUnion = new List<SettlementTransfer>();
        foreach (var member in commonSnapshot.Members)
        {
            session.UserId = member.ProfileId;
            boundary.Balances = commonSnapshot with { Members = commonSnapshot.Members.AsEnumerable().Reverse().ToList() };
            viewModel = Preview();
            await viewModel.Initialize(parameter);
            var outgoing = viewModel.OutgoingTransfers.Select(ToTransfer).ToArray();
            var incoming = viewModel.IncomingTransfers.Select(ToTransfer).ToArray();
            if (!viewModel.HasPlan || !outgoing.SequenceEqual(commonPlan.Transfers.Where(transfer => transfer.FromThreadMemberId == member.ThreadMemberId)) ||
                !incoming.SequenceEqual(commonPlan.Transfers.Where(transfer => transfer.ToThreadMemberId == member.ThreadMemberId)))
                throw new InvalidOperationException("Personal transfers must be filtered from the same complete group plan for every viewer.");
            if (viewModel.HasOutgoingTransfers != (outgoing.Length > 0) || viewModel.HasIncomingTransfers != (incoming.Length > 0))
                throw new InvalidOperationException("Personal section visibility does not match the relevant transfers.");
            outgoingUnion.AddRange(outgoing);
            incomingUnion.AddRange(incoming);
        }
        check(outgoingUnion.Count == commonPlan.Transfers.Count && incomingUnion.Count == commonPlan.Transfers.Count &&
              outgoingUnion.ToHashSet().SetEquals(commonPlan.Transfers) && incomingUnion.ToHashSet().SetEquals(commonPlan.Transfers),
            "Every viewer sees only their outgoing and incoming subset of the same minimum group plan");

        session.UserId = MemberId(100);
        var multipleMemberships = Snapshot(-6m, 6m, -4m, 4m);
        multipleMemberships.Members[3] = multipleMemberships.Members[3] with { ProfileId = session.UserId };
        boundary.Balances = multipleMemberships;
        await viewModel.RefreshAsync();
        check(viewModel.HasOutgoingTransfers && viewModel.HasIncomingTransfers &&
              viewModel.OutgoingTransfers.Single() is { FromThreadMemberId: var from, Amount: 6m } && from == MemberId(1) &&
              viewModel.IncomingTransfers.Single() is { ToThreadMemberId: var to, Amount: 4m } && to == MemberId(4),
            "All memberships of the logged-in account are included in the correct payment sections");

        foreach (var row in viewModel.OutgoingTransfers.Concat(viewModel.IncomingTransfers))
        {
            await viewModel.RecordSettlementCommand.ExecuteAsync(row);
            if (navigation.Target != typeof(SettlementViewModel) ||
                navigation.Parameter is not SettlementNavigationParameter opened || opened.Thread.ThreadId != parameter.ThreadId ||
                opened.Prefill is not { } prefill || prefill.FromThreadMemberId != row.FromThreadMemberId ||
                prefill.ToThreadMemberId != row.ToThreadMemberId || prefill.Amount != row.Amount || prefill.CurrencyCode != "PLN")
                throw new InvalidOperationException("Recording a suggested transfer must preserve its group, payer, recipient, amount and currency.");
        }
        check(boundary.Mutations == 0,
            "Outgoing and incoming suggestions open the exact prefilled settlement form without recording a payment");

        var reads = boundary.BalanceReads;
        boundary.Balances = Snapshot(-7m, 7m);
        await viewModel.RefreshAsync();
        check(boundary.BalanceReads == reads + 1 && viewModel.OutgoingTransfers.Single().Amount == 7m &&
              !viewModel.HasIncomingTransfers && viewModel.OutgoingTransfers.Single().AmountText.Contains("PLN") && boundary.Mutations == 0,
            "Personal refresh fetches current balances and displays currency without submitting payments");

        boundary.RejectBalances = true;
        await viewModel.RefreshAsync();
        check(!viewModel.HasPlan && !viewModel.HasOutgoingTransfers && !viewModel.HasIncomingTransfers &&
              viewModel.OutgoingTransfers.Count == 0 && viewModel.IncomingTransfers.Count == 0 && !string.IsNullOrWhiteSpace(viewModel.ErrorMessage),
            "Failed balance refresh clears both personal payment sections instead of keeping stale suggestions");
        boundary.RejectBalances = false;

        foreach (var invalid in new[]
                 {
                     Snapshot(-1m, 0.99m),
                     Snapshot(-6m, 6m) with { Members = null! },
                     Snapshot(-6m, 6m) with { Members = [null!] },
                     Snapshot(-6m, 6m) with { ThreadId = MemberId(2000) },
                     Snapshot(-6m, 6m) with { CurrencyCode = "EUR" }
                 })
        {
            boundary.Balances = invalid;
            await viewModel.RefreshAsync();
            if (viewModel.HasPlan || viewModel.OutgoingTransfers.Count != 0 || viewModel.IncomingTransfers.Count != 0 ||
                string.IsNullOrWhiteSpace(viewModel.ErrorMessage))
                throw new InvalidOperationException("Invalid, mismatched or incomplete balances must not produce personal transfer instructions.");
        }
        check(true, "Invalid totals, malformed members and mismatched group or currency responses are rejected");

        boundary.Balances = Snapshot(0m, -6m, 6m);
        await viewModel.RefreshAsync();
        check(viewModel.HasPlan && !viewModel.HasOutgoingTransfers && !viewModel.HasIncomingTransfers &&
              string.IsNullOrEmpty(viewModel.ErrorMessage) && !string.IsNullOrWhiteSpace(viewModel.StatusText) &&
              !viewModel.StatusText.Contains("Wszyscy", StringComparison.OrdinalIgnoreCase),
            "A viewer with zero balance sees a personal settled state while other members still owe money");

        var labelled = Snapshot(-2m, -3m, 5m);
        labelled.Members[0] = labelled.Members[0] with { DisplayName = "Alex", ProfileId = null };
        labelled.Members[1] = labelled.Members[1] with { DisplayName = "Alex", IsActive = false };
        labelled.Members[2] = labelled.Members[2] with { DisplayName = null };
        session.UserId = labelled.Members[2].ProfileId;
        boundary.Balances = labelled;
        await viewModel.RefreshAsync();
        check(viewModel.IncomingTransfers.Count == 2 && viewModel.IncomingTransfers.All(transfer =>
                  transfer.Description.Contains(transfer.FromThreadMemberId.ToString("D"))) &&
              viewModel.IncomingTransfers.Any(transfer => transfer.Description.Contains("były członek")),
            "Personal incoming instructions identify duplicate-name, placeholder and former counterparties");
        session.UserId = labelled.Members[1].ProfileId;
        await viewModel.RefreshAsync();
        check(viewModel.OutgoingTransfers.Single().Description.Contains(MemberId(3).ToString("D")),
            "Personal outgoing instructions identify an unnamed recipient by membership ID");

        foreach (var missingUser in new Guid?[] { null, Guid.Empty, MemberId(999), MemberId(1) })
        {
            session.UserId = missingUser;
            boundary.Balances = labelled;
            reads = boundary.BalanceReads;
            await viewModel.RefreshAsync();
            if (viewModel.HasPlan || viewModel.OutgoingTransfers.Count != 0 || viewModel.IncomingTransfers.Count != 0 ||
                string.IsNullOrWhiteSpace(viewModel.ErrorMessage))
                throw new InvalidOperationException("A missing account or unmatched ProfileId must not expose personal payment instructions.");
            if ((!missingUser.HasValue || missingUser == Guid.Empty) && boundary.BalanceReads != reads)
                throw new InvalidOperationException("A missing session must be rejected before balance requests.");
        }
        check(true, "Missing sessions and unrelated account or membership IDs cannot match placeholder memberships");

        session.UserId = MemberId(100);
        boundary.Balances = Snapshot(-8m, 8m);
        await viewModel.RefreshAsync();
        var staleRow = viewModel.OutgoingTransfers.Single();
        var navigationsBeforeRefresh = navigation.ForwardCount;
        boundary.DelayBalances();
        var pending = viewModel.RefreshAsync();
        await boundary.BalanceRequestStarted!.Task.WaitAsync(TimeSpan.FromSeconds(10));
        check(viewModel.IsLoading && !viewModel.HasPlan && viewModel.OutgoingTransfers.Count == 0 && viewModel.IncomingTransfers.Count == 0,
            "Refreshing immediately removes all previously displayed personal payment instructions");
        await viewModel.RecordSettlementCommand.ExecuteAsync(staleRow);
        check(!viewModel.RecordSettlementCommand.CanExecute(staleRow) && navigation.ForwardCount == navigationsBeforeRefresh,
            "A stale suggested transfer cannot open a settlement form while balances are being refreshed");
        viewModel.CancelCalculation();
        boundary.ReleaseBalances();
        await pending;
        check(!viewModel.IsLoading && !viewModel.HasPlan && viewModel.OutgoingTransfers.Count == 0 && viewModel.IncomingTransfers.Count == 0,
            "Leaving the personal screen during a fetch cannot publish a late payment plan");
        boundary.Balances = Snapshot(-9m, 9m);
        await viewModel.RefreshAsync();
        check(viewModel.HasPlan && viewModel.OutgoingTransfers.Single().Amount == 9m && viewModel.CanRefresh,
            "The personal screen can reload current balances after cancellation");

        boundary.DelayBalances();
        pending = viewModel.RefreshAsync();
        await boundary.BalanceRequestStarted!.Task.WaitAsync(TimeSpan.FromSeconds(10));
        viewModel.CancelCommand.Execute(null);
        boundary.ReleaseBalances();
        await pending;
        check(!viewModel.IsLoading && !viewModel.HasPlan && viewModel.CanRefresh && !string.IsNullOrWhiteSpace(viewModel.ErrorMessage),
            "The personal cancel action stops loading, displays feedback and allows retry");

        boundary.Balances = Snapshot(Enumerable.Repeat(-2m, 15).Concat(Enumerable.Repeat(3m, 10)).ToArray());
        await viewModel.RefreshAsync();
        check(viewModel.HasPlan && viewModel.HasOutgoingTransfers && viewModel.StatusText.Contains("nie została potwierdzona"),
            "Personal suggestions disclose when the full large-group plan has no proven minimum");

        var contactPreview = Preview();
        reads = boundary.BalanceReads;
        await contactPreview.Initialize(parameter with { IsContact = true });
        check(!contactPreview.CanRefresh && !contactPreview.HasPlan && boundary.BalanceReads == reads &&
              !string.IsNullOrWhiteSpace(contactPreview.ErrorMessage),
            "The personal group settlement screen rejects contact navigation before fetching balances");

        await viewModel.CloseCommand.ExecuteAsync(null);
        check(navigation.BackCount == 1, "The personal settlement screen returns through the navigation service");
    }

    private static async Task RunGroupIntegrationChecksAsync(Action<bool, string> check)
    {
        var boundary = new GroupBoundary();
        var session = new Session();
        var navigation = new Navigation();
        using var provider = CreateProvider(boundary, session);
        ThreadDetailsViewModel Details() => new(provider.GetRequiredService<IMediator>(),
            navigation, session, new Popups());
        var details = Details();
        await details.Initialize(new(boundary.ThreadId, "Grupa", false));
        check(details.HasDetails && details.CanOpenSettlementPlan,
            "Group details expose navigation to the personal settlement screen");
        var reads = boundary.BalanceReads;
        await details.OpenSettlementPlanCommand.ExecuteAsync(null);
        check(navigation.Target == typeof(GroupSettlementPlanViewModel) &&
              navigation.Parameter is ThreadNavigationParameter { IsContact: false } parameter && parameter.ThreadId == boundary.ThreadId &&
              boundary.BalanceReads == reads && boundary.Mutations == 0,
            "The group action opens a separate screen for that group without computing or submitting payments in the parent");

        var contact = Details();
        await contact.Initialize(new(boundary.ThreadId, "Kontakt", true));
        var navigations = navigation.ForwardCount;
        reads = boundary.BalanceReads;
        await contact.OpenSettlementPlanCommand.ExecuteAsync(null);
        check(!contact.CanOpenSettlementPlan && navigation.ForwardCount == navigations &&
              boundary.BalanceReads == reads && boundary.Mutations == 0,
            "Contact details cannot navigate to group settlement suggestions");
    }

    private static ServiceProvider CreateProvider(GroupBoundary boundary, Session session)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ISecureStorageService>(session);
        services.AddApiClients(ContractApi.BaseUrl);
        services.AddApplication();
        services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => boundary));
        return services.BuildServiceProvider();
    }

    private static SettlementTransfer ToTransfer(SettlementTransferViewModel row)
        => new(row.FromThreadMemberId, row.ToThreadMemberId, row.Amount);

    private static void AssertOptimal(decimal[] balances)
    {
        var snapshot = Snapshot(balances);
        var actual = SettlementPlanCalculator.Calculate(snapshot);
        var expected = MinimumTransfersByPartition(balances);
        if (actual.Status != SettlementPlanStatus.Optimal || actual.Transfers.Count != expected)
            throw new InvalidOperationException($"Expected {expected} transfers for [{string.Join(", ", balances)}], got {actual.Transfers.Count} ({actual.Status}).");
        AssertConservation(snapshot, actual);
    }

    private static void AssertConservation(ThreadBalancesResponseDto snapshot, SettlementPlanResult result)
    {
        var original = snapshot.Members.ToDictionary(member => member.ThreadMemberId, member => member.Balance);
        var remaining = new Dictionary<Guid, decimal>(original);
        foreach (var transfer in result.Transfers)
        {
            if (transfer.Amount <= 0 || transfer.FromThreadMemberId == transfer.ToThreadMemberId ||
                !original.TryGetValue(transfer.FromThreadMemberId, out var payerBalance) || payerBalance >= 0 ||
                !original.TryGetValue(transfer.ToThreadMemberId, out var recipientBalance) || recipientBalance <= 0)
                throw new InvalidOperationException("Every settlement must directly connect a debtor to a creditor with a positive amount.");
            remaining[transfer.FromThreadMemberId] += transfer.Amount;
            remaining[transfer.ToThreadMemberId] -= transfer.Amount;
        }
        if (remaining.Values.Any(balance => balance != 0m))
            throw new InvalidOperationException("The settlement transfers do not clear every balance exactly.");
    }

    // Enumerate set partitions independently of transfer selection. A component with k
    // nonzero balances needs at least k - 1 transfers, so maximize zero-sum components.
    private static int MinimumTransfersByPartition(decimal[] input)
    {
        var balances = input.Where(balance => balance != 0m).ToArray();
        if (balances.Length == 0) return 0;
        var sums = new decimal[balances.Length];
        var maximumZeroSumGroups = 1;
        Visit(0, 0);
        return balances.Length - maximumZeroSumGroups;

        void Visit(int index, int groups)
        {
            if (index == balances.Length)
            {
                if (groups > maximumZeroSumGroups && sums.Take(groups).All(sum => sum == 0m))
                    maximumZeroSumGroups = groups;
                return;
            }
            for (var group = 0; group < groups; group++)
            {
                sums[group] += balances[index];
                Visit(index + 1, groups);
                sums[group] -= balances[index];
            }
            sums[groups] = balances[index];
            Visit(index + 1, groups + 1);
            sums[groups] = 0m;
        }
    }

    private static int LargestFirstTransferCount(IEnumerable<decimal> input)
    {
        var debts = input.Where(balance => balance < 0m).Select(balance => -balance).ToList();
        var credits = input.Where(balance => balance > 0m).ToList();
        var count = 0;
        while (debts.Count > 0)
        {
            debts.Sort((a, b) => b.CompareTo(a));
            credits.Sort((a, b) => b.CompareTo(a));
            var amount = Math.Min(debts[0], credits[0]);
            debts[0] -= amount;
            credits[0] -= amount;
            if (debts[0] == 0m) debts.RemoveAt(0);
            if (credits[0] == 0m) credits.RemoveAt(0);
            count++;
        }
        return count;
    }

    private static IEnumerable<T[]> Permutations<T>(T[] input)
    {
        if (input.Length == 0) { yield return []; yield break; }
        for (var i = 0; i < input.Length; i++)
        {
            var rest = input.Where((_, index) => index != i).ToArray();
            foreach (var tail in Permutations(rest)) yield return [input[i], .. tail];
        }
    }

    private static ThreadBalancesResponseDto Snapshot(params decimal[] balances)
        => new(MemberId(1000), "PLN", balances.Select((balance, index) =>
            new MemberBalanceResponseDto(MemberId(index + 1), $"Member {index + 1}", MemberId(index + 100), true, balance)).ToList());

    private static Guid MemberId(int index) => Guid.Parse($"00000000-0000-0000-0000-{index:x12}");

    private sealed class GroupBoundary : HttpMessageHandler
    {
        public Guid ThreadId { get; } = MemberId(1000);
        public ThreadBalancesResponseDto Balances { get; set; } = Snapshot(-4m, -3m, -3m, 4m, 6m);
        public bool RejectBalances { get; set; }
        public int BalanceReads { get; private set; }
        public int Mutations { get; private set; }
        public TaskCompletionSource? BalanceRequestStarted { get; private set; }
        private TaskCompletionSource? _balanceRelease;

        public void DelayBalances()
        {
            BalanceRequestStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);
            _balanceRelease = new(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        public void ReleaseBalances() => _balanceRelease!.SetResult();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (request.Method != HttpMethod.Get)
            {
                Mutations++;
                throw new InvalidOperationException("Settlement preview must never write to the backend.");
            }
            var path = request.RequestUri!.AbsolutePath;
            object response;
            if (path.EndsWith("/balances"))
            {
                BalanceReads++;
                if (_balanceRelease is not null)
                {
                    var release = _balanceRelease;
                    BalanceRequestStarted!.TrySetResult();
                    await release.Task.WaitAsync(ct);
                    if (ReferenceEquals(_balanceRelease, release)) _balanceRelease = null;
                }
                if (RejectBalances)
                    return new(HttpStatusCode.Forbidden)
                    {
                        Content = new StringContent("{\"status\":403,\"detail\":\"Balances unavailable\"}", Encoding.UTF8, "application/json")
                    };
                response = Balances;
            }
            else if (path == $"/api/threads/{ThreadId}")
                response = new ThreadDetailsResponseDto(ThreadId, "Grupa", "PLN", new(1, "GROUP", "Group"),
                    DateTimeOffset.UnixEpoch, [new(MemberId(1), "Member 1", MemberId(100), new(1, "Admin"), ThreadId)]);
            else if (path.EndsWith("/expenses")) response = Array.Empty<ExpensePreviewResponseDto>();
            else throw new InvalidOperationException($"Unexpected group request: {path}");
            return new(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(response), Encoding.UTF8, "application/json")
            };
        }
    }

    private sealed class Navigation : INavigationService
    {
        public Type? Target { get; private set; }
        public object? Parameter { get; private set; }
        public int ForwardCount { get; private set; }
        public int BackCount { get; private set; }
        public Task GoToAsync<TViewModel>() where TViewModel : class => Task.CompletedTask;
        public Task GoToAsync<TViewModel, TParameter>(TParameter parameter) where TViewModel : class
        {
            Target = typeof(TViewModel);
            Parameter = parameter;
            ForwardCount++;
            return Task.CompletedTask;
        }
        public Task GoToAndClearStackAsync<TViewModel>() where TViewModel : class => Task.CompletedTask;
        public Task GoBackAsync() { BackCount++; return Task.CompletedTask; }
    }

    private sealed class Session : ISecureStorageService
    {
        public Guid? UserId { get; set; } = MemberId(100);
        public Task<Guid?> GetUserIdAsync() => Task.FromResult(UserId);
        public Task<string?> GetAccessTokenAsync() => Task.FromResult<string?>("settlement-test");
        public Task SaveAuthSessionAsync(AuthResponse response) => Task.CompletedTask;
        public Task<Guid> GetOrCreateDeviceId() => Task.FromResult(Guid.Empty);
        public Task<Guid?> GetDeviceId() => Task.FromResult<Guid?>(Guid.Empty);
        public Task<string?> GetRefreshTokenAsync() => Task.FromResult<string?>(null);
        public Task<DateTimeOffset?> GetAccessTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
        public Task<DateTimeOffset?> GetRefreshTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
        public Task<Guid?> GetSessionIdAsync() => Task.FromResult<Guid?>(null);
        public Task ClearAuthSessionAsync() => Task.CompletedTask;
    }

    private sealed class Popups : IPopupService
    {
        public Task<TResult?> ShowAsync<TPopupViewModel, TParameter, TResult>(TParameter parameter) where TPopupViewModel : class
            => Task.FromResult(default(TResult));
        public Task ShowInfoAsync(string title, string message, string buttonText = "OK") => Task.CompletedTask;
        public Task ShowErrorAsync(string title, string message, string buttonText = "OK") => Task.CompletedTask;
        public Task<bool> ShowConfirmAsync(string title, string message, string accept = "OK", string cancel = "Anuluj") => Task.FromResult(true);
    }
}
