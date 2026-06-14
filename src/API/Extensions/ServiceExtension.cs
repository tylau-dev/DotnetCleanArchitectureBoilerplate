using API.Common.ExceptionHandling;
using Microsoft.Extensions.DependencyInjection;

namespace API.Extensions;

/// <summary>
/// Dependency injection registration for the API layer (see ADR-012).
/// </summary>
public static class ServiceExtension
{
    /// <summary>
    /// Adds the API layer's services to the dependency injection container.
    /// </summary>
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
