namespace PiggyApp.UserProfile.Application.Persons.Dtos.Responses
{
    public sealed record PersonResponseDto(
        Guid UserId,
        string FirstName,
        string LastName,
        DateOnly DateOfBirth);
}
