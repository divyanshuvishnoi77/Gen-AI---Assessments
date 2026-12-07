namespace SmeErp.Application.Common;

public class ServiceResult
{
    public bool Succeeded { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public static ServiceResult Success() => new() { Succeeded = true };

    public static ServiceResult Failure(params string[] errors) =>
        new() { Succeeded = false, Errors = errors };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Value { get; init; }

    public static ServiceResult<T> Success(T value) =>
        new() { Succeeded = true, Value = value };

    public new static ServiceResult<T> Failure(params string[] errors) =>
        new() { Succeeded = false, Errors = errors };
}