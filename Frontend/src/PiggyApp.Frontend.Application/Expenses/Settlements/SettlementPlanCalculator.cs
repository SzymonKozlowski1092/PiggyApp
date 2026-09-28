using System.Numerics;
using PiggyApp.Frontend.Contracts.Expenses.Responses;

namespace PiggyApp.Frontend.Application.Expenses.Settlements;

public static class SettlementPlanCalculator
{
    public const int MaxExactMembers = 20;

    private static readonly BigInteger DecimalMaxMantissa = (BigInteger.One << 96) - 1;
    private static readonly BigInteger[] PowersOfTen = Enumerable.Range(0, 29)
        .Select(exponent => BigInteger.Pow(10, exponent)).ToArray();

    public static SettlementPlanResult Calculate(
        ThreadBalancesResponseDto? snapshot, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (snapshot?.Members is null || string.IsNullOrWhiteSpace(snapshot.CurrencyCode))
            return Invalid("Brakuje pełnych danych salda grupy. Odśwież dane i spróbuj ponownie.");

        var source = snapshot.Members.ToArray();
        var identities = new HashSet<Guid>();
        var scale = 0;
        foreach (var member in source)
        {
            ct.ThrowIfCancellationRequested();
            if (member is null || member.ThreadMemberId == Guid.Empty || !identities.Add(member.ThreadMemberId))
                return Invalid("Dane salda zawierają brakujący lub powtórzony identyfikator członka.");
            scale = Math.Max(scale, GetScale(member.Balance));
        }

        var members = source.Where(member => member.Balance != 0m)
            .Select(member => new Member(member.ThreadMemberId, member.ThreadMemberId.ToString("N"),
                ToUnits(member.Balance, scale)))
            .OrderBy(member => member.SortKey, StringComparer.Ordinal)
            .ToArray();

        var total = BigInteger.Zero;
        foreach (var member in members)
        {
            ct.ThrowIfCancellationRequested();
            total += member.Balance;
        }
        if (!total.IsZero)
            return Invalid("Suma sald członków nie wynosi zero. Odśwież dane przed wyliczeniem planu.");

        var transfers = new List<UnitTransfer>();
        var unresolved = ExtractExactPairs(members, transfers, ct);
        var candidate = SettleGroup(unresolved, ct);
        var debtorCount = unresolved.Count(member => member.Balance.Sign < 0);
        var lowerBound = Math.Max(debtorCount, unresolved.Length - debtorCount);
        var status = SettlementPlanStatus.Optimal;

        if (candidate.Count == lowerBound)
        {
            transfers.AddRange(candidate);
        }
        else if (unresolved.Length <= MaxExactMembers)
        {
            foreach (var group in FindOptimalGroups(unresolved, ct))
                transfers.AddRange(SettleGroup(group, ct));
        }
        else
        {
            transfers.AddRange(candidate);
            status = SettlementPlanStatus.Simplified;
        }

        var payments = new List<SettlementTransfer>(transfers.Count);
        foreach (var transfer in transfers
            .OrderBy(transfer => transfer.From.SortKey, StringComparer.Ordinal)
            .ThenBy(transfer => transfer.To.SortKey, StringComparer.Ordinal))
        {
            ct.ThrowIfCancellationRequested();
            if (!TryToDecimal(transfer.Amount, scale, out var amount))
                return Invalid("Kwoty przelewów przekraczają obsługiwaną dokładność. Nie można bezpiecznie wyświetlić planu.");
            payments.Add(new(transfer.From.Id, transfer.To.Id, amount));
        }

        return new(status, Array.AsReadOnly(payments.ToArray()),
            status == SettlementPlanStatus.Simplified
                ? "Uproszczony plan — minimalna liczba przelewów nie została potwierdzona dla tej dużej grupy."
                : null);
    }

    private static SettlementPlanResult Invalid(string message)
        => new(SettlementPlanStatus.InvalidBalances, Array.Empty<SettlementTransfer>(), message);

    private static Member[] ExtractExactPairs(
        Member[] members, List<UnitTransfer> transfers, CancellationToken ct)
    {
        var creditorsByAmount = new Dictionary<BigInteger, Queue<Member>>();
        foreach (var member in members)
        {
            ct.ThrowIfCancellationRequested();
            if (member.Balance.Sign <= 0) continue;
            if (!creditorsByAmount.TryGetValue(member.Balance, out var queue))
                creditorsByAmount.Add(member.Balance, queue = new());
            queue.Enqueue(member);
        }

        var matched = new HashSet<Guid>();
        foreach (var debtor in members)
        {
            ct.ThrowIfCancellationRequested();
            if (debtor.Balance.Sign >= 0 ||
                !creditorsByAmount.TryGetValue(-debtor.Balance, out var queue) || queue.Count == 0)
                continue;

            var creditor = queue.Dequeue();
            transfers.Add(new(debtor, creditor, creditor.Balance));
            matched.Add(debtor.Id);
            matched.Add(creditor.Id);
        }

        return members.Where(member => !matched.Contains(member.Id)).ToArray();
    }

    private static List<Member[]> FindOptimalGroups(Member[] members, CancellationToken ct)
    {
        var stateCount = 1 << members.Length;
        var zeroSums = new bool[stateCount];
        var groupCounts = new byte[stateCount];
        var sum = BigInteger.Zero;
        var previousMask = 0;

        for (var index = 1; index < stateCount; index++)
        {
            if ((index & 1023) == 0) ct.ThrowIfCancellationRequested();
            var mask = index ^ (index >> 1);
            var changedBit = mask ^ previousMask;
            var memberIndex = BitOperations.TrailingZeroCount((uint)changedBit);
            sum += (mask & changedBit) != 0 ? members[memberIndex].Balance : -members[memberIndex].Balance;
            zeroSums[mask] = sum.IsZero;
            previousMask = mask;
        }

        for (var mask = 1; mask < stateCount; mask++)
        {
            if ((mask & 1023) == 0) ct.ThrowIfCancellationRequested();
            byte best = 0;
            for (var bits = mask; bits != 0; bits &= bits - 1)
            {
                var bit = bits & -bits;
                best = Math.Max(best, groupCounts[mask ^ bit]);
            }
            groupCounts[mask] = (byte)(best + (zeroSums[mask] ? 1 : 0));
        }

        var groups = new List<Member[]>();
        var currentGroup = new List<Member>();
        var remainingMask = stateCount - 1;
        while (remainingMask != 0)
        {
            ct.ThrowIfCancellationRequested();
            var target = groupCounts[remainingMask] - (zeroSums[remainingMask] ? 1 : 0);
            for (var bits = remainingMask; bits != 0; bits &= bits - 1)
            {
                var bit = bits & -bits;
                var predecessor = remainingMask ^ bit;
                if (groupCounts[predecessor] != target) continue;
                currentGroup.Add(members[BitOperations.TrailingZeroCount((uint)bit)]);
                remainingMask = predecessor;
                break;
            }

            if (remainingMask == 0 || zeroSums[remainingMask])
            {
                groups.Add(currentGroup.ToArray());
                currentGroup.Clear();
            }
        }
        return groups;
    }

    private static List<UnitTransfer> SettleGroup(Member[] members, CancellationToken ct)
    {
        var debtors = members.Where(member => member.Balance.Sign < 0)
            .OrderByDescending(member => -member.Balance)
            .ThenBy(member => member.SortKey, StringComparer.Ordinal).ToArray();
        var creditors = members.Where(member => member.Balance.Sign > 0)
            .OrderByDescending(member => member.Balance)
            .ThenBy(member => member.SortKey, StringComparer.Ordinal).ToArray();
        var owed = debtors.Select(member => -member.Balance).ToArray();
        var due = creditors.Select(member => member.Balance).ToArray();
        var transfers = new List<UnitTransfer>();
        var debtorIndex = 0;
        var creditorIndex = 0;

        while (debtorIndex < debtors.Length && creditorIndex < creditors.Length)
        {
            ct.ThrowIfCancellationRequested();
            var amount = BigInteger.Min(owed[debtorIndex], due[creditorIndex]);
            transfers.Add(new(debtors[debtorIndex], creditors[creditorIndex], amount));
            owed[debtorIndex] -= amount;
            due[creditorIndex] -= amount;
            if (owed[debtorIndex].IsZero) debtorIndex++;
            if (due[creditorIndex].IsZero) creditorIndex++;
        }
        return transfers;
    }

    private static int GetScale(decimal value) => (decimal.GetBits(value)[3] >> 16) & 0xff;

    private static BigInteger ToUnits(decimal value, int scale)
    {
        var bits = decimal.GetBits(value);
        var mantissa = (BigInteger)(uint)bits[0] + ((BigInteger)(uint)bits[1] << 32) +
            ((BigInteger)(uint)bits[2] << 64);
        var sourceScale = (bits[3] >> 16) & 0xff;
        var units = mantissa * PowersOfTen[scale - sourceScale];
        return bits[3] < 0 ? -units : units;
    }

    private static bool TryToDecimal(BigInteger units, int scale, out decimal value)
    {
        while (scale > 0 && units % 10 == 0)
        {
            units /= 10;
            scale--;
        }
        if (units <= 0 || units > DecimalMaxMantissa)
        {
            value = 0;
            return false;
        }
        value = new decimal(unchecked((int)(uint)(units & uint.MaxValue)),
            unchecked((int)(uint)((units >> 32) & uint.MaxValue)),
            unchecked((int)(uint)((units >> 64) & uint.MaxValue)), false, (byte)scale);
        return true;
    }

    private sealed record Member(Guid Id, string SortKey, BigInteger Balance);
    private sealed record UnitTransfer(Member From, Member To, BigInteger Amount);
}
