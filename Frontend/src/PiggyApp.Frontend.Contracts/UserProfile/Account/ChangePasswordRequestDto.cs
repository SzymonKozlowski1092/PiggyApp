using System.Text.Json.Serialization;

namespace PiggyApp.Frontend.Contracts.UserProfile.Account;

public sealed record ChangePasswordRequestDto(
    [property: JsonPropertyName("oldPassword")] string OldPassword,
    [property: JsonPropertyName("newPassword")] string NewPassword,
    [property: JsonPropertyName("repeatNewPassword")] string RepeatNewPassword);
