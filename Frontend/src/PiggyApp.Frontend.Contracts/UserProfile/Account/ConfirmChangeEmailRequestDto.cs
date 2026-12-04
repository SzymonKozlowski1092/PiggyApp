using System.Text.Json.Serialization;

namespace PiggyApp.Frontend.Contracts.UserProfile.Account;

public sealed record ConfirmChangeEmailRequestDto([property: JsonPropertyName("code")] string Code);
