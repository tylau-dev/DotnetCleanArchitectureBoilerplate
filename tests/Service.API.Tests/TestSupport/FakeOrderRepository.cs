using System.Collections.Concurrent;
using Service.Domain.Orders;
using Service.Domain.Orders.ValueObjects;

namespace Service.API.Tests.TestSupport;

/// <summary>
/// In-memory <see cref="IOrderRepository"/> used by <see cref="ApiWebApplicationFactory"/> to avoid
/// depending on a real database in integration tests.
/// </summary>
public sealed class FakeOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> orders = new();

    /// <inheritdoc />
    public Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default) =>
        Task.FromResult(orders.GetValueOrDefault(id.Value));

    /// <inheritdoc />
    public Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        orders[order.Id.Value] = order;

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<bool> ExistsAsync(OrderId id, CancellationToken cancellationToken = default) =>
        Task.FromResult(orders.ContainsKey(id.Value));
}
