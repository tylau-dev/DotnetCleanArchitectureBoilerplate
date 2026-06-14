using Microsoft.AspNetCore.Http;

namespace API.Common.Models;

/// <summary>
/// Standardized API response envelope (see ADR-002).
/// </summary>
/// <typeparam name="T">The type of the response payload.</typeparam>
public sealed record Result<T>
{
    /// <summary>Gets a value indicating whether the request succeeded.</summary>
    public required bool Success { get; init; }

    /// <summary>Gets the response payload, if any.</summary>
    public T? Data { get; init; }

    /// <summary>Gets the error messages, if any.</summary>
    public IReadOnlyCollection<string> Errors { get; init; } = [];

    /// <summary>Gets the HTTP status code to return to the client.</summary>
    public required int StatusCode { get; init; }

    /// <summary>Creates a successful <see cref="Result{T}"/>.</summary>
    /// <param name="data">The response payload.</param>
    /// <param name="statusCode">The HTTP status code to return.</param>
    public static Result<T> Ok(T data, int statusCode = StatusCodes.Status200OK) =>
        new() { Success = true, Data = data, StatusCode = statusCode };

    /// <summary>Creates a failed <see cref="Result{T}"/>.</summary>
    /// <param name="errors">The error messages describing the failure.</param>
    /// <param name="statusCode">The HTTP status code to return.</param>
    public static Result<T> Failure(IReadOnlyCollection<string> errors, int statusCode) =>
        new() { Success = false, Errors = errors, StatusCode = statusCode };
}
