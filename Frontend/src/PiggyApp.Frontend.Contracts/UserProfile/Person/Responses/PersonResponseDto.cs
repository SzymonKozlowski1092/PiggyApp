namespace PiggyApp.Frontend.Contracts.UserProfile.Person.Responses
{
    public sealed record PersonResponseDto(
        Guid UserId,
        string FirstName,
        string LastName,
        DateOnly DateOfBirth);
}
