namespace PiggyApp.Frontend.Contracts.Common.ApiResult
{
    public sealed record ApiError(
        string? Type,
        string? Title,
        int? Status,
        string? Detail,
        string? Instance,
        Dictionary<string, string[]>? Errors,
        string? TraceId,
        string? HttpMethod)
    {
        public static ApiError FromRaw(string message, int? status = null)
        {
            return new ApiError(
                Type: "unknown_error",
                Title: "API Error",
                Status: status,
                Detail: message,
                Instance: null,
                Errors: null,
                TraceId: null,
                HttpMethod: null);
        }
    }
}
