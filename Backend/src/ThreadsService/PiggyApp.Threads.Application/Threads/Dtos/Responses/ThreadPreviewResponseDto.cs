using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Dtos.Responses
{
    public sealed record ThreadPreviewResponseDto(
        Guid Id,
        string Name,
        string CurrencyCode,
        ThreadTypePreviewDto ThreadType);
}
