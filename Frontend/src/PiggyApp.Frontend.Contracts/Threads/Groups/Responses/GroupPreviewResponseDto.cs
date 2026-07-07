using PiggyApp.Frontend.Contracts.Threads.ThreadTypes.Responses;

namespace PiggyApp.Frontend.Contracts.Threads.Groups.Responses
{
    public sealed record GroupPreviewResponseDto(
        Guid Id,
        string Name,
        string? AvatarUrl,
        string CurrencyCode,
        ThreadTypePreviewDto ThreadType);
}
