namespace PiggyApp.Identity.Application.Abstractions.Authentication
{
    public interface IUserContext
    {
        bool IsAuthenticated { get; }
        Guid? UserId { get; }
        string? Email { get; }
    }
}
