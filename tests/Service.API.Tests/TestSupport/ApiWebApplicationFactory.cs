using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Service.Domain.Common;
using Service.Domain.Orders;

namespace Service.API.Tests.TestSupport;

/// <summary>
/// <see cref="WebApplicationFactory{TEntryPoint}"/> that replaces the persistence layer with
/// in-memory fakes so Orders endpoint tests can run without a real database.
/// </summary>
public sealed class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    /// <inheritdoc />
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false);
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IOrderRepository>();
            services.AddSingleton<IOrderRepository, FakeOrderRepository>();

            services.RemoveAll<IUnitOfWork>();
            services.AddSingleton<IUnitOfWork, FakeUnitOfWork>();
        });
    }
}
