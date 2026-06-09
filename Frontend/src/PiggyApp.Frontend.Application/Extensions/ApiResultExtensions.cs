using PiggyApp.Frontend.Contracts.Common.ApiResult;

namespace PiggyApp.Frontend.Application.Extensions
{
    public static class ApiResultExtensions
    {
        public static bool BuildValidationMessage(this ApiResult result, out string message)
        {
            message = "";

            if (!result.IsSuccess)
            {
                var error = result.ErrorResponse;

                if (error?.Errors?.Any() == true)
                {
                    var validationMessage = string.Join(
                        Environment.NewLine,
                        error.Errors.Select(x =>
                            $"{x.Key}: {string.Join(", ", x.Value)}"));

                    return true;
                }

                return false;
            }

            return false;
        }
    }
}
