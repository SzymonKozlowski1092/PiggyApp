using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMember;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadType;

namespace PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.Thread;

public sealed record ThreadDetailsResponseDto(
    Guid Id,
    string Name,
    string CurrencyCode,
    ThreadTypeResponsePreviewDto ThreadType,
    DateTimeOffset UpdatedAt,
    List<ThreadMemberResponseDto> Members);