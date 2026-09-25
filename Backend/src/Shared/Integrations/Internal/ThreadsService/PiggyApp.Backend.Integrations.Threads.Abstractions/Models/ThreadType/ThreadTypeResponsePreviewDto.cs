namespace PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadType;

public sealed record ThreadTypeResponsePreviewDto(
    int Id,
    string Code,
    string Name);