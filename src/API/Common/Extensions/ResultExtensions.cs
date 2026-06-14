using API.Common.Models;
using Microsoft.AspNetCore.Http;

namespace API.Common.Extensions;

/// <summary>
/// Extension methods for converting <see cref="Result{T}"/> instances into <see cref="IResult"/> responses.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Converts a <see cref="Result{T}"/> into an <see cref="IResult"/> serialized as JSON with the
    /// <see cref="Result{T}.StatusCode"/> as the HTTP status code.
    /// </summary>
    /// <param name="result">The result to convert.</param>
    public static IResult ToHttpResult<T>(this Result<T> result) =>
        Results.Json(result, statusCode: result.StatusCode);
}
