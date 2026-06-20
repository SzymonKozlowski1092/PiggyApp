using Grpc.Core;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Infrastructure.Grpc
{
    public static class RpcExceptionMapper
    {
        public static ApplicationResult ToApplicationResult(this RpcException exception)
        {
            var error = exception.ToApplicationError();

            return ApplicationResult.Failure(error);
        }

        public static ApplicationResult<T> ToApplicationResult<T>(this RpcException exception)
        {
            var error = exception.ToApplicationError();

            return ApplicationResult<T>.Failure(error);
        }

        public static IApplicationError ToApplicationError(this RpcException exception)
        {
            var message = string.IsNullOrWhiteSpace(exception.Status.Detail)
                ? GetDefaultMessage(exception.StatusCode)
                : exception.Status.Detail;

            return exception.StatusCode switch
            {
                StatusCode.NotFound =>
                    new NotFound(message),

                StatusCode.InvalidArgument =>
                    new BadRequest(message),

                StatusCode.AlreadyExists =>
                    new Conflict(message),

                StatusCode.PermissionDenied =>
                    new Forbidden(message),

                StatusCode.Unauthenticated =>
                    new Unauthorized(message),

                StatusCode.FailedPrecondition =>
                    new BadRequest(message),

                StatusCode.DeadlineExceeded =>
                    new InternalServerError(message),

                StatusCode.Cancelled =>
                    new InternalServerError(message),

                StatusCode.Unavailable =>
                    new InternalServerError(message),

                StatusCode.Internal =>
                    new InternalServerError(message),

                _ =>
                    new InternalServerError(message)
            };
        }

        private static string GetDefaultMessage(StatusCode statusCode)
        {
            return statusCode switch
            {
                StatusCode.NotFound => "Resource was not found.",
                StatusCode.InvalidArgument => "Invalid request.",
                StatusCode.AlreadyExists => "Resource already exists.",
                StatusCode.PermissionDenied => "Permission denied.",
                StatusCode.Unauthenticated => "Authentication is required.",
                StatusCode.FailedPrecondition => "Request precondition failed.",
                StatusCode.Unavailable => "Service is unavailable.",
                StatusCode.DeadlineExceeded => "Request deadline was exceeded.",
                StatusCode.Cancelled => "Request was cancelled.",
                StatusCode.Internal => "Internal server error.",
                _ => "gRPC request failed."
            };
        }
    }
}