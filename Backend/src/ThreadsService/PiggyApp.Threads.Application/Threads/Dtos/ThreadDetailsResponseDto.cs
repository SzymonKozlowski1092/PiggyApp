using PiggyApp.Threads.Application.ThreadsMembers.Dtos.Responses;
using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Dtos
{
    public sealed record ThreadDetailsResponseDto(
        Guid Id,
        string Name,
        //Avatar
        string CurrencyCode,
        ThreadTypeResponsePreviewDto ThreadType,
        DateTimeOffset UpdatedAt,
        List<ThreadMemberResponseDto> Members);
}
