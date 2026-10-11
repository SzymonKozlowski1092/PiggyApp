using PiggyApp.Frontend.Core.Constants.Threads;

namespace PiggyApp.Frontend.Contracts.Threads.Requests;

public sealed record CreateGroupRequest(string Name, string CurrencyCode);

public sealed record CreateContactRequest(string ContactDisplayName, string CurrencyCode);

public sealed record CreateInviteCodeRequest(ThreadTypeFilter ThreadType, Guid? ThreadId, string? CurrencyCode);
