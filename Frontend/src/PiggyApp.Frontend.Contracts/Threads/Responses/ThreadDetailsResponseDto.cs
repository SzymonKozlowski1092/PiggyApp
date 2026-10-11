using PiggyApp.Frontend.Contracts.Threads.ThreadTypes.Responses;

namespace PiggyApp.Frontend.Contracts.Threads.Responses;

public sealed record ThreadDetailsResponseDto(
    Guid Id,
    string Name,
    string CurrencyCode,
    ThreadTypePreviewDto ThreadType,
    DateTimeOffset UpdatedAt,
    List<ThreadMemberResponseDto> Members);

public sealed record ThreadMemberResponseDto(
    Guid Id,
    string DisplayName,
    Guid? ProfileId,
    ThreadMemberRoleResponseDto Role,
    Guid ThreadId);

public sealed record ThreadMemberRoleResponseDto(int Id, string Name);
