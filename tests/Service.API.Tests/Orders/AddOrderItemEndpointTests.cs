using System.Net;
using System.Net.Http.Json;
using Service.API.Common.Models;
using Service.API.Tests.TestSupport;

namespace Service.API.Tests.Orders;

public sealed class AddOrderItemEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client;

    public AddOrderItemEndpointTests(ApiWebApplicationFactory factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Should_Return200_When_OrderExistsAndIsDraft()
    {
        var orderId = await CreateOrderAsync();

        var request = new
        {
            ProductId = Guid.NewGuid(),
            ProductName = "Widget",
            UnitPrice = 9.99m,
            Currency = "USD",
            Quantity = 2,
        };

        var response = await client.PostAsJsonAsync($"/orders/{orderId}/items", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Result<object?>>();

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal((int)HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task Should_Return404_When_OrderDoesNotExist()
    {
        var request = new
        {
            ProductId = Guid.NewGuid(),
            ProductName = "Widget",
            UnitPrice = 9.99m,
            Currency = "USD",
            Quantity = 2,
        };

        var response = await client.PostAsJsonAsync($"/orders/{Guid.NewGuid()}/items", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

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
}
