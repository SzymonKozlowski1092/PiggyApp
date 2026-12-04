using System.Text.Json.Serialization;

namespace PiggyApp.Frontend.Contracts.UserProfile.Account;

public sealed record SendChangeEmailRequestDto([property: JsonPropertyName("newEmail")] string NewEmail);
