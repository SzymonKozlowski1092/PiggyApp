namespace PiggyApp.Identity.Domain.Entities
{
    public sealed class Person
    {
        public Guid UserId { get; set; } //PK and FK to User
        public User User { get; set; } = null!;

        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }
    }
}
