using Microsoft.Extensions.Logging;

namespace API.Common.Logging;

/// <summary>
/// Extension methods that prefix log messages with the project's structured numeric log identifiers.
/// </summary>
/// <remarks>
/// Log identifiers follow the format <c>[LogLevel][Layer][Incremental]</c>, e.g. <c>2101</c> = Warning /
/// API / 01. Layers: 1 = API, 2 = Application, 3 = Domain, 4 = Infrastructure, 5 = Cross-cutting.
/// </remarks>
public static class LoggingExtensions
{
    /// <summary>Logs an informational message prefixed with the given structured log identifier.</summary>
    public static void LogInformationWithId(this ILogger logger, int logId, string message, params object?[] args)
        => logger.LogInformation($"[{logId}] {message}", args);

    /// <summary>Logs a warning message prefixed with the given structured log identifier.</summary>
    public static void LogWarningWithId(this ILogger logger, int logId, string message, params object?[] args)
        => logger.LogWarning($"[{logId}] {message}", args);

    /// <summary>Logs an error message and exception prefixed with the given structured log identifier.</summary>
    public static void LogErrorWithId(this ILogger logger, int logId, Exception exception, string message, params object?[] args)
        => logger.LogError(exception, $"[{logId}] {message}", args);

    /// <summary>Logs that a request failed validation.</summary>
    public static void LogValidationFailed(this ILogger logger, string requestPath)
        => logger.LogWarningWithId(2101, "Validation failed for {RequestPath}", requestPath);

    /// <summary>Logs that a requested resource was not found.</summary>
    public static void LogResourceNotFound(this ILogger logger, string requestPath)
        => logger.LogWarningWithId(2102, "Resource not found for {RequestPath}", requestPath);

    /// <summary>Logs that a request was rejected because the order is in a state that does not permit it.</summary>
    public static void LogInvalidOrderState(this ILogger logger, string requestPath)
        => logger.LogWarningWithId(2103, "Invalid order state for {RequestPath}", requestPath);

    /// <summary>Logs that an unhandled exception was thrown while processing a request.</summary>
    public static void LogUnhandledException(this ILogger logger, Exception exception, string requestPath)
        => logger.LogErrorWithId(3101, exception, "Unhandled exception while processing {RequestPath}", requestPath);
}
