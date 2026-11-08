namespace PiggyApp.Shared.Integrations.Ocr.Configuration
{
    public sealed class OcrOptions
    {
        public const string SectionName = "Ocr";
        public const string AzureProvider = "Azure";
        public const string GoogleProvider = "Google";

        public string Provider { get; set; } = AzureProvider;
        // Retained for compatibility with existing Azure deployments.
        public string Endpoint { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public GoogleOcrOptions Google { get; set; } = new();
    }
}
