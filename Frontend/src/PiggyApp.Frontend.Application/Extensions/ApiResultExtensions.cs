using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.Common.ApiResult;

namespace PiggyApp.Frontend.Application.Extensions
{
    public static class ApiResultExtensions
    {
        public static bool BuildValidationMessage(this ApiResult result, out string message)
        {
            message = string.Empty;

            if (result.IsSuccess)
            {
                return false;
            }

            var error = result.ErrorResponse;
            if (error?.Errors?.Any() != true)
            {
                return false;
            }

            message = BuildValidationMessage(error);
            return true;
        }

        public static AppError ToAppError(
            this ApiResult result, string fallbackMessage, int fallbackCode = -1, bool includeServerDetails = true)
        {
            var error = result.ErrorResponse;

            return new AppError(
                error?.Status ?? fallbackCode,
                includeServerDetails || error?.Type == "http_request_error" || error?.Status == 408
                    ? GetUserMessage(error, fallbackMessage)
                    : fallbackMessage);
        }

        private static string GetUserMessage(ApiError? error, string fallbackMessage)
        {
            if (error?.Errors?.Any() == true)
            {
                return BuildValidationMessage(error);
            }

            if (!string.IsNullOrWhiteSpace(error?.Detail))
            {
                return error.Detail;
            }

            if (!string.IsNullOrWhiteSpace(error?.Title))
            {
                return error.Title;
            }

            return fallbackMessage;
        }

        private static string BuildValidationMessage(ApiError error)
        {
            return string.Join(
                Environment.NewLine,
                error.Errors!.Select(x =>
                    $"{x.Key}: {string.Join(", ", x.Value)}"));
        }
    }
}
