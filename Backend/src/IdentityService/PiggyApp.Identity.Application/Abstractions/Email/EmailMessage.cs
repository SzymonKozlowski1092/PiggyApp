namespace PiggyApp.Identity.Application.Abstractions.Email
{
    public sealed class EmailMessage
    {
        public required string To { get; init; } 
        public required string Subject { get; init; }
        public required string TextBody { get; init; }
        public string HtmlBody { get; init; } = string.Empty;
    }
}
