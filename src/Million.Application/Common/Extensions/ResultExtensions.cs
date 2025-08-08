using FluentResults;

namespace Million.Application.Common.Extensions;

public static class ResultExtensions
{
    public static class ErrorTypes
    {
        public const string Unauthorized = nameof(Unauthorized);
        public const string NotFound = nameof(NotFound);
        public const string BadRequest = nameof(BadRequest);
        public const string Forbidden = nameof(Forbidden);
        public const string InternalServerError = nameof(InternalServerError);
    }

    public static Result<T> Unauthorized<T>(string message = "Unauthorized")
    {
        return Result.Fail(new Error(message).WithMetadata("StatusCode", 401).WithMetadata("ErrorType", ErrorTypes.Unauthorized));
    }

    public static Result<T> NotFound<T>(string message = "Not found")
    {
        return Result.Fail(new Error(message).WithMetadata("StatusCode", 404).WithMetadata("ErrorType", ErrorTypes.NotFound));
    }

    public static Result<T> BadRequest<T>(string message = "Bad request")
    {
        return Result.Fail(new Error(message).WithMetadata("StatusCode", 400).WithMetadata("ErrorType", ErrorTypes.BadRequest));
    }

    public static Result<T> Forbidden<T>(string message = "Forbidden")
    {
        return Result.Fail(new Error(message).WithMetadata("StatusCode", 403).WithMetadata("ErrorType", ErrorTypes.Forbidden));
    }

    public static Result<T> InternalServerError<T>(string message = "Internal server error")
    {
        return Result.Fail(new Error(message).WithMetadata("StatusCode", 500).WithMetadata("ErrorType", ErrorTypes.InternalServerError));
    }

    public static int GetStatusCode<T>(this Result<T> result)
    {
        if (result.IsSuccess) return 200;

        var firstError = result.Errors.FirstOrDefault();
        if (firstError?.Metadata.TryGetValue("StatusCode", out var statusCode) == true)
        {
            return (int)statusCode;
        }

        return firstError?.Metadata.TryGetValue("ErrorType", out var errorType) == true
            ? errorType.ToString() switch
            {
                ErrorTypes.Unauthorized => 401,
                ErrorTypes.NotFound => 404,
                ErrorTypes.BadRequest => 400,
                ErrorTypes.Forbidden => 403,
                ErrorTypes.InternalServerError => 500,
                _ => 400
            }
            : 400;
    }

    public static int GetStatusCode(this Result result)
    {
        if (result.IsSuccess) return 200;

        var firstError = result.Errors.FirstOrDefault();
        if (firstError?.Metadata.TryGetValue("StatusCode", out var statusCode) == true)
        {
            return (int)statusCode;
        }

        return firstError?.Metadata.TryGetValue("ErrorType", out var errorType) == true
            ? errorType.ToString() switch
            {
                ErrorTypes.Unauthorized => 401,
                ErrorTypes.NotFound => 404,
                ErrorTypes.BadRequest => 400,
                ErrorTypes.Forbidden => 403,
                ErrorTypes.InternalServerError => 500,
                _ => 400
            }
            : 400;
    }

    public static string GetFirstErrorMessage<T>(this Result<T> result)
    {
        return result.Errors.FirstOrDefault()?.Message ?? "An error occurred";
    }

    public static string GetFirstErrorMessage(this Result result)
    {
        return result.Errors.FirstOrDefault()?.Message ?? "An error occurred";
    }
}
