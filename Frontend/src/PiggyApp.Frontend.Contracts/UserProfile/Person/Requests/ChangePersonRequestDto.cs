using System.Text.Json.Serialization;

namespace PiggyApp.Frontend.Contracts.UserProfile.Person.Requests;

public sealed record ChangePersonRequestDto(
    [property: JsonPropertyName("firstName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? FirstName,
    [property: JsonPropertyName("lastName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? LastName,
    [property: JsonPropertyName("dateOfBirth"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    DateOnly? DateOfBirth);
