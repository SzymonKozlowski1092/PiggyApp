namespace PiggyApp.Identity.Infrastructure.Services.Email
{
    public sealed class EmailSettings
    {
        public string Host { get; set; } = default!;
        public int Port { get; set; }
        public string UserName { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string From { get; set; } = default!;
        public string FromName { get; set; } = default!;
        public bool UseSsl { get; set; }
    }
}
