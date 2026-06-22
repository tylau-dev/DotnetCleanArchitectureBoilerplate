using System.Net;
using System.Net.Http.Json;
using Service.API.Common.Models;
using Service.API.Tests.TestSupport;
using Service.Application.Common.Dtos;
using Service.Application.Orders.Dtos;

namespace Service.API.Tests.Orders;

/// <summary>
/// Integration tests for <c>GET /orders</c> — empty-store and validation scenarios.
/// Each test class holds its own <see cref="ApiWebApplicationFactory"/> fixture so the
/// in-memory <see cref="FakeOrderRepository"/> starts empty for every class.
/// </summary>
public sealed class GetOrdersEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client;

    public GetOrdersEndpointTests(ApiWebApplicationFactory factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Should_Return200WithEmptyPage_When_NoOrdersExist()
    {
        var response = await client.GetAsync("/orders");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Result<PagedResultDto<OrderDto>>>();

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data.Items);
        Assert.Equal(0, result.Data.TotalCount);
    }

    [Fact]
    public async Task Should_Return400_When_PageIsInvalid()
    {
        var response = await client.GetAsync("/orders?page=0");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Result<object?>>();

        Assert.NotNull(result);
        Assert.False(result.Success);
    }

    [Fact]
    public async Task Should_Return400_When_PageSizeExceedsMaximum()
    {
        var response = await client.GetAsync("/orders?pageSize=101");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Result<object?>>();

        Assert.NotNull(result);
        Assert.False(result.Success);
    }
}

/// <summary>
/// Integration tests for <c>GET /orders</c> — verifies 2 seeded orders are returned.
/// Separate fixture class so the store starts empty and seeded order count is predictable.
/// </summary>
public sealed class GetOrdersEndpointWithTwoOrdersTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client;

    public GetOrdersEndpointWithTwoOrdersTests(ApiWebApplicationFactory factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Should_Return200WithOrders_When_OrdersExist()
    {
        await CreateOrderAsync();
        await CreateOrderAsync();

        var response = await client.GetAsync("/orders");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<Result<PagedResultDto<OrderDto>>>();

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.Items.Count);
        Assert.Equal(2, result.Data.TotalCount);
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

/// <summary>
/// Integration tests for <c>GET /orders</c> — verifies pagination across 3 seeded orders.
/// Separate fixture class so the store starts empty and seeded order count is predictable.
/// </summary>
public sealed class GetOrdersEndpointPaginationTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client;

    public GetOrdersEndpointPaginationTests(ApiWebApplicationFactory factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Should_Return200WithPaginatedOrders_When_UsingPageParam()
    {
        await CreateOrderAsync();
        await CreateOrderAsync();
        await CreateOrderAsync();

        var page1Response = await client.GetAsync("/orders?page=1&pageSize=2");
        var page1Result = await page1Response.Content.ReadFromJsonAsync<Result<PagedResultDto<OrderDto>>>();

        Assert.Equal(HttpStatusCode.OK, page1Response.StatusCode);
        Assert.NotNull(page1Result);
        Assert.True(page1Result.Success);
        Assert.NotNull(page1Result.Data);
        Assert.Equal(2, page1Result.Data.Items.Count);
        Assert.Equal(3, page1Result.Data.TotalCount);

        var page2Response = await client.GetAsync("/orders?page=2&pageSize=2");
        var page2Result = await page2Response.Content.ReadFromJsonAsync<Result<PagedResultDto<OrderDto>>>();

        Assert.Equal(HttpStatusCode.OK, page2Response.StatusCode);
        Assert.NotNull(page2Result);
        Assert.True(page2Result.Success);
        Assert.NotNull(page2Result.Data);
        Assert.Single(page2Result.Data.Items);
        Assert.Equal(3, page2Result.Data.TotalCount);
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
