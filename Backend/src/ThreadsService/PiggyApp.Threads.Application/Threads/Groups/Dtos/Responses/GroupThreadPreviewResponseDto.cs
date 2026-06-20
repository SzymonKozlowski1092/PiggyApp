using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses
{
    public sealed record GroupThreadPreviewResponseDto(
        Guid Id,
        string Name,
        string? AvatarUrl,
        string CurrencyCode,
        ThreadTypePreviewDto ThreadType);
}
