using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Dtos
{
    public sealed record ThreadPreviewResponseDto(
        Guid Id,
        string Name,
        string CurrencyCode,
        ThreadTypeResponsePreviewDto ThreadType,
        DateTimeOffset UpdatedAt);
}
