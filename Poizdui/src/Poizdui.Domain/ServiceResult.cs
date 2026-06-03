namespace Poizdui.Domain;

public sealed class ServiceResult<T>
{
    public T? Value { get; private init; }
    public string? ErrorMessage { get; private init; }
    public ServiceError? ErrorKind { get; private init; }

    public bool IsSuccess => ErrorKind is null;

    public static ServiceResult<T> Success(T value) =>
        new() { Value = value };

    public static ServiceResult<T> NotFound(string message) =>
        new() { ErrorMessage = message, ErrorKind = ServiceError.NotFound };

    public static ServiceResult<T> BadRequest(string message) =>
        new() { ErrorMessage = message, ErrorKind = ServiceError.BadRequest };

    public static ServiceResult<T> Conflict(string message) =>
        new() { ErrorMessage = message, ErrorKind = ServiceError.Conflict };

    public static ServiceResult<T> Unauthorized(string message = "Unauthorized.") =>
        new() { ErrorMessage = message, ErrorKind = ServiceError.Unauthorized };
}

public sealed class ServiceResult
{
    public string? ErrorMessage { get; private init; }
    public ServiceError? ErrorKind { get; private init; }

    public bool IsSuccess => ErrorKind is null;

    public static ServiceResult Success() => new();

    public static ServiceResult NotFound(string message) =>
        new() { ErrorMessage = message, ErrorKind = ServiceError.NotFound };

    public static ServiceResult BadRequest(string message) =>
        new() { ErrorMessage = message, ErrorKind = ServiceError.BadRequest };
}

public enum ServiceError
{
    BadRequest,
    NotFound,
    Conflict,
    Unauthorized,
}