namespace Users.Domain.Common;

public enum ErrorType
{
    Validation,
    Conflict,
    Unauthorized
}

public sealed class Result<T>
{
    public T? Value { get; }
    public ErrorType? Error { get; }
    public string? Message { get; }
    public bool IsSuccess => Error is null;

    private Result(T? value, ErrorType? error, string? message)
    {
        Value = value;
        Error = error;
        Message = message;
    }

    public static Result<T> Success(T value) => new(value, null, null);
    public static Result<T> Failure(ErrorType error, string message) => new(default, error, message);
}
