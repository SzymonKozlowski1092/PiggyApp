namespace PiggyApp.Frontend.Contracts.UserProfile.Person.Requests
{
    public sealed record CreatePersonRequestDto(
        Guid UserId,
        string FirstName,
        string LastName,
        DateOnly DateOfBirth);
}
