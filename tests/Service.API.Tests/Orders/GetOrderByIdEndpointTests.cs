using System.Net;
using System.Net.Http.Json;
using Service.API.Common.Models;
using Service.API.Tests.TestSupport;
using Service.Application.Orders.Dtos;

namespace Service.API.Tests.Orders;

public sealed class GetOrderByIdEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client;

    public GetOrderByIdEndpointTests(ApiWebApplicationFactory factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Should_Return200WithOrder_When_OrderExists()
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
        var orderId = createResult!.Data;

        var response = await client.GetAsync($"/orders/{orderId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Result<OrderDto>>();

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal(orderId, result.Data!.Id);
        Assert.Equal(createRequest.CustomerId, result.Data.CustomerId);
        Assert.Equal(OrderStatusDto.Draft, result.Data.Status);
    }

    [Fact]
    public async Task Should_Return404_When_OrderDoesNotExist()
    {
        var response = await client.GetAsync($"/orders/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Result<object?>>();

        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.NotEmpty(result.Errors);
        Assert.Equal((int)HttpStatusCode.NotFound, result.StatusCode);
    }
}
