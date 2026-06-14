using API.Common.Logging;
using API.Common.Models;
using Application.Common.Exceptions;
using Domain.Common;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace API.Common.ExceptionHandling;

/// <summary>
/// Maps exceptions raised while processing a request to a <see cref="Result{T}"/> JSON response with
/// an appropriate HTTP status code (see ADR-002 and the API-layer pending decisions it resolves).
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GlobalExceptionHandler"/> class.
    /// </summary>
    /// <param name="logger">The logger used to record handled exceptions.</param>
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        this.logger = logger;
    }

    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, errors) = exception switch
        {
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                validationException.Errors.Select(failure => failure.ErrorMessage).ToList()),
            NotFoundException notFoundException => (
                StatusCodes.Status404NotFound,
                new List<string> { notFoundException.Message }),
            InvalidOrderStateException invalidOrderStateException => (
                StatusCodes.Status409Conflict,
                new List<string> { invalidOrderStateException.Message }),
            _ => (
                StatusCodes.Status500InternalServerError,
                new List<string> { "An unexpected error occurred." }),
        };

        switch (statusCode)
        {
            case StatusCodes.Status400BadRequest:
                logger.LogValidationFailed(httpContext.Request.Path);
                break;
            case StatusCodes.Status404NotFound:
                logger.LogResourceNotFound(httpContext.Request.Path);
                break;
            case StatusCodes.Status409Conflict:
                logger.LogInvalidOrderState(httpContext.Request.Path);
                break;
            default:
                logger.LogUnhandledException(exception, httpContext.Request.Path);
                break;
        }

        var result = Result<object?>.Failure(errors, statusCode);

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(result, cancellationToken).ConfigureAwait(false);

        return true;
    }
}
