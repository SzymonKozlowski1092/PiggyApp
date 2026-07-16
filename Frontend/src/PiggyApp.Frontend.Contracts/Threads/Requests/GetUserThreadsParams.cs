using PiggyApp.Frontend.Core.Constants.Threads;

namespace PiggyApp.Frontend.Contracts.Threads.Requests
{
    public sealed record GetUserThreadsParams(
        string? SearchPhrase,
        int PageNumber,
        int PageSize,
        ThreadTypeFilter? ThreadType = null);
}
