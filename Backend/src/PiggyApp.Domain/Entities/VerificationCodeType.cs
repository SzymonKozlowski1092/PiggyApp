namespace PiggyApp.Domain.Entities
{
    public sealed class VerificationCodeType
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int MaxAttempts { get; set; }
    }
}