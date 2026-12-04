using System.Text.Json.Serialization;

namespace PiggyApp.Frontend.Contracts.UserProfile.Profile.Requests;

public sealed record ChangeUsernameRequestDto([property: JsonPropertyName("username")] string Username);
