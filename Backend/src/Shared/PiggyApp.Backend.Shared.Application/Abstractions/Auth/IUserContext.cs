namespace PiggyApp.Backend.Shared.Application.Abstractions.Auth
{
    public interface IUserContext
    {
        Guid? UserId { get; }
        bool IsAuthenticated { get; }
        string Email { get; }
        string? AccessToken { get; }
    }
}
