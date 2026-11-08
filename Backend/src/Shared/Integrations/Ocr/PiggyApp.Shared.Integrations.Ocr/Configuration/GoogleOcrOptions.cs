namespace PiggyApp.Shared.Integrations.Ocr.Configuration;

public sealed class GoogleOcrOptions
{
    // Leave empty to use Application Default Credentials.
    public string ApiKey { get; set; } = string.Empty;
}
