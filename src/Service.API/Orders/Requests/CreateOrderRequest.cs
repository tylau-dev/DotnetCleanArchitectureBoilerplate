namespace Service.API.Orders.Requests;

/// <summary>
/// Request body for creating a new order.
/// </summary>
/// <param name="CustomerId">The identifier of the customer placing the order.</param>
/// <param name="Street">The shipping address street.</param>
/// <param name="City">The shipping address city.</param>
/// <param name="PostalCode">The shipping address postal code.</param>
/// <param name="Country">The shipping address country.</param>
public sealed record CreateOrderRequest(
    Guid CustomerId,
    string Street,
    string City,
    string PostalCode,
    string Country);
