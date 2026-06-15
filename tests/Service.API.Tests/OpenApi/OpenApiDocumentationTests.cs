using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Service.API.Tests.TestSupport;

namespace Service.API.Tests.OpenApi;

public sealed class OpenApiDocumentationTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly ApiWebApplicationFactory factory;
    private readonly HttpClient client;

    public OpenApiDocumentationTests(ApiWebApplicationFactory factory)
    {
        this.factory = factory;
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Should_ReturnOpenApiDocument_WithOrdersPaths_When_RequestingOpenApiJson()
    {
        var response = await client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var document = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var paths = document!.RootElement.GetProperty("paths");

        Assert.True(paths.TryGetProperty("/orders", out _));
        Assert.True(paths.TryGetProperty("/orders/{id}", out _));
    }

    [Fact]
    public async Task Should_ReturnSwaggerUiPage_When_RequestingSwaggerIndex()
    {
        var response = await client.GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Should_RedirectToSwagger_When_RequestingRoot()
    {
        using var noRedirectClient = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await noRedirectClient.GetAsync("/");

        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Equal("/swagger", response.Headers.Location?.OriginalString);
    }
}
