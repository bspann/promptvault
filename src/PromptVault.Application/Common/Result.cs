namespace PromptVault.Application;

/// <summary>
/// The type of error that occurred.
/// Used to map to appropriate HTTP status codes in the API layer.
/// </summary>
public enum ErrorType
{
    None,
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden,
    Failure
}

/// <summary>
/// Represents the result of an operation that might fail.
/// Use this instead of throwing exceptions for expected failure cases.
/// </summary>
/// <typeparam name="T">The type of the value on success</typeparam>
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public ErrorType ErrorType { get; }

    private Result(bool isSuccess, T? value, string? error, ErrorType errorType)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        ErrorType = errorType;
    }

    /// <summary>
    /// Creates a successful result with a value.
    /// </summary>
    public static Result<T> Success(T value) =>
        new(true, value, null, ErrorType.None);

    /// <summary>
    /// Creates a failed result with an error message.
    /// </summary>
    public static Result<T> Failure(string error, ErrorType type = ErrorType.Failure) =>
        new(false, default, error, type);

    /// <summary>
    /// Creates a "not found" result.
    /// </summary>
    public static Result<T> NotFound(string error = "Resource not found") =>
        new(false, default, error, ErrorType.NotFound);

    /// <summary>
    /// Creates a "conflict" result (e.g., duplicate title).
    /// </summary>
    public static Result<T> Conflict(string error) =>
        new(false, default, error, ErrorType.Conflict);

    /// <summary>
    /// Creates a "validation error" result.
    /// </summary>
    public static Result<T> ValidationError(string error) =>
        new(false, default, error, ErrorType.Validation);
}

/// <summary>
/// Non-generic result for operations that don't return a value.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public ErrorType ErrorType { get; }

    private Result(bool isSuccess, string? error, ErrorType errorType)
    {
        IsSuccess = isSuccess;
        Error = error;
        ErrorType = errorType;
    }

    public static Result Success() => new(true, null, ErrorType.None);
    public static Result Failure(string error, ErrorType type = ErrorType.Failure) => new(false, error, type);
    public static Result NotFound(string error = "Resource not found") => new(false, error, ErrorType.NotFound);
}
