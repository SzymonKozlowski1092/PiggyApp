using System.Text.Json.Serialization;

namespace PiggyApp.Frontend.Contracts.Auth.Requests;

public sealed record SendPasswordResetRequest([property: JsonPropertyName("email")] string Email);
