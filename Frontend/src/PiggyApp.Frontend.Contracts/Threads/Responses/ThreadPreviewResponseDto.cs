using PiggyApp.Frontend.Contracts.Threads.ThreadTypes.Responses;

namespace PiggyApp.Frontend.Contracts.Threads.Responses
{
    public sealed record ThreadPreviewResponseDto(
        Guid Id,
        string Name,
        string CurrencyCode,
        ThreadTypePreviewDto ThreadType,
        DateTimeOffset UpdatedAt);
}
