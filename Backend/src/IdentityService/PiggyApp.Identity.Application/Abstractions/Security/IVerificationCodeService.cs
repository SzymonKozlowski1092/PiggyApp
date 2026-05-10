namespace PiggyApp.Identity.Application.Abstractions.Security
{
    public interface IVerificationCodeService
    {
        string Generate(int digits);
        public string HashCode(Guid userId, string code);
        public bool VerifyCode(Guid userId, string code, string codeHash);
    }
}
