namespace GiaSach.Application.Common.Models;

public sealed class ApiResponse<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    public IReadOnlyCollection<string> Errors { get; init; } = Array.Empty<string>();
    public string? TraceId { get; init; }

    public static ApiResponse<T> Ok(T data, string message = "Success.", string? traceId = null) =>
        new() { Success = true, Message = message, Data = data, TraceId = traceId };

    public static ApiResponse<T> Fail(IEnumerable<string> errors, string message = "Request failed.", string? traceId = null) =>
        new() { Success = false, Message = message, Errors = errors.ToArray(), TraceId = traceId };
}

public sealed class ApiResponse
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public IReadOnlyCollection<string> Errors { get; init; } = Array.Empty<string>();
    public string? TraceId { get; init; }

    public static ApiResponse Ok(string message = "Success.", string? traceId = null) =>
        new() { Success = true, Message = message, TraceId = traceId };

    public static ApiResponse Fail(IEnumerable<string> errors, string message = "Request failed.", string? traceId = null) =>
        new() { Success = false, Message = message, Errors = errors.ToArray(), TraceId = traceId };
}
