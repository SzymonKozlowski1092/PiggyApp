namespace PiggyApp.Application.Authentication.Dtos
{
    public class ConfirmEmailDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
    }
}
