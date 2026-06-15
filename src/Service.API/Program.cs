using Microsoft.OpenApi;
using Service.API.Extensions;
using Service.API.Orders;
using Service.Application.Extensions;
using Service.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApiServices();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "Order Management API",
            Version = "v1",
            Description = "Minimal API endpoints for managing orders within the Order Management bounded context.",
        };

        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Order Management API v1"));
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.UseHttpsRedirection();

app.UseExceptionHandler();

app.MapOrderEndpoints();

app.Run();

/// <summary>
/// Entry point marker that allows <c>WebApplicationFactory&lt;TEntryPoint&gt;</c>
/// to reference this assembly's host from integration tests.
/// </summary>
public partial class Program;
