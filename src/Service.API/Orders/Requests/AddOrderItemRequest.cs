namespace Service.API.Orders.Requests;

/// <summary>
/// Request body for adding a line item to an order.
/// </summary>
/// <param name="ProductId">The identifier of the product being added.</param>
/// <param name="ProductName">The display name of the product.</param>
/// <param name="UnitPrice">The unit price of the product.</param>
/// <param name="Currency">The ISO 4217 currency code for <paramref name="UnitPrice"/>.</param>
/// <param name="Quantity">The quantity of the product being added.</param>
public sealed record AddOrderItemRequest(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    string Currency,
    int Quantity);
