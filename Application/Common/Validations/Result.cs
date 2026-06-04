using System.Net;

namespace Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; init; }
        public string? Message { get; init; }
        public bool IsFailure => !IsSuccess;

        protected Result(bool isSuccess, string? message)
        {
            if (!isSuccess && message == null)
                throw new InvalidOperationException("Failure result must have an error message.");

            IsSuccess = isSuccess;
            Message = message;
        }

        public static Result Success() => new(true, null);
        public static Result Failure(string message) => new(false, message);
    }

    public class Result<T>
    {
        public bool IsSuccess { get; init; }
        public bool IsFailure => !IsSuccess;
        public HttpStatusCode? StatusCode { get; init; }
        public string? Message { get; init; }
        public T? Value { get; init; }


        protected Result(bool isSuccess, T? value, string? message, HttpStatusCode? statusCode)
        {
            IsSuccess = isSuccess;
            StatusCode = statusCode;
            Value = value;
            Message = message;
        }

        public static Result<T> Success(T? value, string? message = null, HttpStatusCode? statusCode = HttpStatusCode.OK)
            => new(true, value, message ?? "Operation successful.", statusCode);

        public static Result<T> Failure(string? message = null, HttpStatusCode? statusCode = HttpStatusCode.BadRequest)
            => new(false, default, message ?? "Operation failed.", statusCode);

        public static Result<T> FailureX(T? value, string? message = null, HttpStatusCode? statusCode = HttpStatusCode.BadRequest)
            => new(false, value, message ?? "Operation failed.", statusCode);
    }

}
