using System.Net;
using System.Net.Http.Json;
using Service.API.Common.Models;
using Service.API.Tests.TestSupport;

namespace Service.API.Tests.Orders;

public sealed class CreateOrderEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client;

    public CreateOrderEndpointTests(ApiWebApplicationFactory factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Should_Return201WithOrderId_When_RequestIsValid()
    {
        var request = new
        {
            CustomerId = Guid.NewGuid(),
            Street = "123 Main St",
            City = "Springfield",
            PostalCode = "12345",
            Country = "USA",
        };

        var response = await client.PostAsJsonAsync("/orders", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var result = await response.Content.ReadFromJsonAsync<Result<Guid>>();

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotEqual(Guid.Empty, result.Data);
        Assert.Equal((int)HttpStatusCode.Created, result.StatusCode);
    }

    [Fact]
    public async Task Should_Return400WithValidationErrors_When_CustomerIdIsEmpty()
    {
        var request = new
        {
            CustomerId = Guid.Empty,
            Street = "123 Main St",
            City = "Springfield",
            PostalCode = "12345",
            Country = "USA",
        };

        var response = await client.PostAsJsonAsync("/orders", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Result<object?>>();

        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.NotEmpty(result.Errors);
        Assert.Equal((int)HttpStatusCode.BadRequest, result.StatusCode);
    }
}
