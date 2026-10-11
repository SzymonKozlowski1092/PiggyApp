namespace PiggyApp.Frontend.Application.Abstractions.Storage;

public sealed record AuthSessionSnapshot(
    string? AccessToken, string? RefreshToken, Guid? SessionId, Guid? UserId);
