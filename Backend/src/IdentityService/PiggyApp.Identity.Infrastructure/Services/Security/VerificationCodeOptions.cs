namespace PiggyApp.Identity.Infrastructure.Services.Security
{
    public sealed class VerificationCodeOptions
    {
        public string Salt { get; set; } = null!;
    }
}
