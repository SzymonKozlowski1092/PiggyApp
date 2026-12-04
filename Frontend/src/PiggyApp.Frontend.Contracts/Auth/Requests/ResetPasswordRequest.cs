using System.Text.Json.Serialization;

namespace PiggyApp.Frontend.Contracts.Auth.Requests;

public sealed record ResetPasswordRequest(
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("newPassword")] string NewPassword,
    [property: JsonPropertyName("repeatNewPassword")] string RepeatNewPassword);
