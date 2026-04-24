namespace PiggyApp.Frontend.Core.Models
{
    public sealed class Person
    {
        public Guid UserId { get; set; }

        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
    }
}
