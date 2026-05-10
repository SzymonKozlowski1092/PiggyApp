namespace PiggyApp.Identity.Application.Authentication.Dtos
{
    public sealed class AuthResponseDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public DateTimeOffset AccessTokenExpiresAt { get; set; }
        public DateTimeOffset RefreshTokenExpiresAt { get; set; }
        public Guid SessionId { get; set; } 
    }
}
