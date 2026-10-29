using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadType;

namespace PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.Thread
{
    public sealed record ThreadPreviewResponseDto(
        Guid Id,
        string Name,
        string CurrencyCode,
        ThreadTypeResponsePreviewDto ThreadType,
        DateTimeOffset UpdatedAt);
}
