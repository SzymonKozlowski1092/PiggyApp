namespace PiggyApp.Frontend.Application.Expenses.Settlements;

public enum SettlementPlanStatus
{
    /// <summary>The transfer count is proven to be the smallest possible.</summary>
    Optimal,

    /// <summary>The balances are settled exactly, but the transfer count is not proven minimal.</summary>
    Simplified,

    /// <summary>No plan is produced because the supplied balances cannot be safely settled.</summary>
    InvalidBalances
}

/// <summary>A suggested direct payment from an original debtor to an original creditor.</summary>
public sealed record SettlementTransfer(
    Guid FromThreadMemberId, Guid ToThreadMemberId, decimal Amount);

/// <summary>A read-only calculation result; calculating a plan never records payments.</summary>
public sealed record SettlementPlanResult(
    SettlementPlanStatus Status,
    IReadOnlyList<SettlementTransfer> Transfers,
    string? Message);
