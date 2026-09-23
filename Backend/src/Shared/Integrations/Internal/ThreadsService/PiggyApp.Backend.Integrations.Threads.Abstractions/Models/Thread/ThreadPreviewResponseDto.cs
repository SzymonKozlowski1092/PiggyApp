using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadType;

namespace PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread
{
    public sealed record ThreadPreviewResponseDto(
        Guid Id,
        string Name,
        string CurrencyCode,
        ThreadTypeResponsePreviewDto ThreadType,
        DateTimeOffset UpdatedAt);
}
