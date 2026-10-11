using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;

public sealed record SettlementNavigationParameter(ThreadNavigationParameter Thread, SettlementPrefill? Prefill = null);

public sealed record SettlementPrefill(
    Guid FromThreadMemberId, Guid ToThreadMemberId, decimal Amount, string CurrencyCode);
