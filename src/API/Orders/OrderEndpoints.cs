using API.Common.Extensions;
using API.Common.Models;
using API.Orders.Requests;
using Application.Orders.Commands;
using Application.Orders.Dtos;
using Application.Orders.Queries;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace API.Orders;

/// <summary>
/// Maps HTTP endpoints for the Orders bounded context to their corresponding Application-layer
/// commands and queries.
/// </summary>
public static class OrderEndpoints
{
    /// <summary>
    /// Registers the Orders endpoints on the given <paramref name="app"/>.
    /// </summary>
    /// <param name="app">The endpoint route builder to register the endpoints on.</param>
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/orders").WithTags("Orders");

        group.MapPost("/", CreateOrderAsync)
            .WithName("CreateOrder")
            .WithSummary("Creates a new order.")
            .WithDescription("Creates a new order for the specified customer and shipping address.")
            .Produces<Result<Guid>>(StatusCodes.Status201Created)
            .Produces<Result<object?>>(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:guid}", GetOrderByIdAsync)
            .WithName("GetOrderById")
            .WithSummary("Gets an order by ID.")
            .WithDescription("Retrieves the order with the specified ID, including its line items.")
            .Produces<Result<OrderDto>>(StatusCodes.Status200OK)
            .Produces<Result<object?>>(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/items", AddOrderItemAsync)
            .WithName("AddOrderItem")
            .WithSummary("Adds an item to an order.")
            .WithDescription("Adds a line item to the order with the specified ID.")
            .Produces<Result<object?>>(StatusCodes.Status200OK)
            .Produces<Result<object?>>(StatusCodes.Status400BadRequest)
            .Produces<Result<object?>>(StatusCodes.Status404NotFound)
            .Produces<Result<object?>>(StatusCodes.Status409Conflict);

        group.MapPost("/{id:guid}/place", PlaceOrderAsync)
            .WithName("PlaceOrder")
            .WithSummary("Places an order.")
            .WithDescription("Transitions the order with the specified ID from Draft to Placed.")
            .Produces<Result<object?>>(StatusCodes.Status200OK)
            .Produces<Result<object?>>(StatusCodes.Status400BadRequest)
            .Produces<Result<object?>>(StatusCodes.Status404NotFound)
            .Produces<Result<object?>>(StatusCodes.Status409Conflict);

        group.MapPost("/{id:guid}/ship", ShipOrderAsync)
            .WithName("ShipOrder")
            .WithSummary("Ships an order.")
            .WithDescription("Transitions the order with the specified ID from Placed to Shipped.")
            .Produces<Result<object?>>(StatusCodes.Status200OK)
            .Produces<Result<object?>>(StatusCodes.Status400BadRequest)
            .Produces<Result<object?>>(StatusCodes.Status404NotFound)
            .Produces<Result<object?>>(StatusCodes.Status409Conflict);

        group.MapPost("/{id:guid}/cancel", CancelOrderAsync)
            .WithName("CancelOrder")
            .WithSummary("Cancels an order.")
            .WithDescription("Cancels the order with the specified ID.")
            .Produces<Result<object?>>(StatusCodes.Status200OK)
            .Produces<Result<object?>>(StatusCodes.Status400BadRequest)
            .Produces<Result<object?>>(StatusCodes.Status404NotFound)
            .Produces<Result<object?>>(StatusCodes.Status409Conflict);

        return app;
    }

    private static async Task<IResult> CreateOrderAsync(
        CreateOrderRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var orderId = await sender.Send(
            new CreateOrderCommand(request.CustomerId, request.Street, request.City, request.PostalCode, request.Country),
            cancellationToken).ConfigureAwait(false);

        var result = Result<Guid>.Ok(orderId, StatusCodes.Status201Created);

        return Results.Created($"/orders/{orderId}", result);
    }

    private static async Task<IResult> GetOrderByIdAsync(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var order = await sender.Send(new GetOrderByIdQuery(id), cancellationToken).ConfigureAwait(false);

        if (order is null)
        {
            return Result<OrderDto?>.Failure(["Order not found."], StatusCodes.Status404NotFound).ToHttpResult();
        }

        return Result<OrderDto>.Ok(order).ToHttpResult();
    }

    private static async Task<IResult> AddOrderItemAsync(
        Guid id,
        AddOrderItemRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new AddOrderItemCommand(id, request.ProductId, request.ProductName, request.UnitPrice, request.Currency, request.Quantity),
            cancellationToken).ConfigureAwait(false);

        return Result<object?>.Ok(null).ToHttpResult();
    }

    private static async Task<IResult> PlaceOrderAsync(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new PlaceOrderCommand(id), cancellationToken).ConfigureAwait(false);

        return Result<object?>.Ok(null).ToHttpResult();
    }

    private static async Task<IResult> ShipOrderAsync(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new ShipOrderCommand(id), cancellationToken).ConfigureAwait(false);

        return Result<object?>.Ok(null).ToHttpResult();
    }

    private static async Task<IResult> CancelOrderAsync(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new CancelOrderCommand(id), cancellationToken).ConfigureAwait(false);

        return Result<object?>.Ok(null).ToHttpResult();
    }
}
