using PiggyApp.Threads.Application.GroupThreadsMembers.Dtos.Responses;
using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses
{
    public sealed record GroupThreadResponseDto(
        Guid Id,
        string CurrencyCode,
        ThreadTypePreviewDto ThreadType,
        DateTimeOffset UpdatedAt,
        string Name,
        List<GroupThreadMemberResponseDto> Members);
}
