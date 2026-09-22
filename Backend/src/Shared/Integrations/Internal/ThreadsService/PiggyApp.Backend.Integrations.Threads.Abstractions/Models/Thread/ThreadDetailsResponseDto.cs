using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadType;

namespace PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;

public sealed record ThreadDetailsResponseDto(
    Guid Id,
    string Name,
    string CurrencyCode,
    ThreadTypeResponsePreviewDto ThreadType,
    DateTimeOffset UpdatedAt,
    List<ThreadMemberResponseDto> Members);