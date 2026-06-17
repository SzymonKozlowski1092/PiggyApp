using Grpc.Core;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Application.Results.Errors.Abstractions;

namespace PiggyApp.Backend.Shared.Infrastructure.Grpc
{
    public static class ApplicationErrorRpcExceptionMapper
    {
        public static RpcException ToRpcException(this ApplicationResult result)
        {
            if (result.IsSuccess)
            {
                throw new InvalidOperationException("Cannot convert successful result to RpcException.");
            }

            return result.Error!.ToRpcException();
        }

        public static RpcException ToRpcException<T>(this ApplicationResult<T> result)
        {
            if (result.IsSuccess)
            {
                throw new InvalidOperationException("Cannot convert successful result to RpcException.");
            }

            return result.Error!.ToRpcException();
        }

        public static RpcException ToRpcException(this IApplicationError error)
        {
            var statusCode = error.ToStatusCode();
            var message = string.IsNullOrWhiteSpace(error.Message)
                ? GetDefaultMessage(statusCode)
                : error.Message;

            return new RpcException(new Status(statusCode, message));
        }

        public static StatusCode ToStatusCode(this IApplicationError error)
        {
            return error switch
            {
                NotFound =>
                    StatusCode.NotFound,

                BadRequest =>
                    StatusCode.InvalidArgument,

                Conflict =>
                    StatusCode.AlreadyExists,

                Forbidden =>
                    StatusCode.PermissionDenied,

                Unauthorized =>
                    StatusCode.Unauthenticated,

                InternalServerError =>
                    StatusCode.Internal,

                _ =>
                    StatusCode.Unknown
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