namespace PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadType;

public sealed record ThreadTypeResponsePreviewDto(
    int Id,
    string Code,
    string Name);