using System.Net;
using System.Net.Http.Json;
using Service.API.Common.Models;
using Service.API.Tests.TestSupport;

namespace Service.API.Tests.Orders;

public sealed class ShipOrderEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client;

    public ShipOrderEndpointTests(ApiWebApplicationFactory factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Should_Return200_When_OrderIsPlaced()
    {
        var orderId = await CreateOrderAsync();
        await AddItemAsync(orderId);
        await client.PostAsync($"/orders/{orderId}/place", content: null);

        var response = await client.PostAsync($"/orders/{orderId}/ship", content: null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Result<object?>>();

        Assert.NotNull(result);
        Assert.True(result.Success);
    }

    [Fact]
    public async Task Should_Return409_When_OrderIsStillDraft()
    {
        var orderId = await CreateOrderAsync();

        var response = await client.PostAsync($"/orders/{orderId}/ship", content: null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Result<object?>>();

        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.NotEmpty(result.Errors);
    }

    private async Task<Guid> CreateOrderAsync()
    {
        var createRequest = new
        {
            CustomerId = Guid.NewGuid(),
            Street = "123 Main St",
            City = "Springfield",
            PostalCode = "12345",
            Country = "USA",
        };

        var createResponse = await client.PostAsJsonAsync("/orders", createRequest);
        var createResult = await createResponse.Content.ReadFromJsonAsync<Result<Guid>>();

        return createResult!.Data;
    }

    private async Task AddItemAsync(Guid orderId)
    {
        var request = new
        {
            ProductId = Guid.NewGuid(),
            ProductName = "Widget",
            UnitPrice = 9.99m,
            Currency = "USD",
            Quantity = 2,
        };

        await client.PostAsJsonAsync($"/orders/{orderId}/items", request);
    }
}
