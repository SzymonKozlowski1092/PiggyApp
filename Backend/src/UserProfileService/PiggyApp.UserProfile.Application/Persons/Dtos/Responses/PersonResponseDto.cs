namespace PiggyApp.UserProfile.Application.Persons.Dtos.Responses
{
    public sealed record PersonResponseDto(
        string FirstName,
        string LastName,
        DateOnly DateOfBirth);
}
