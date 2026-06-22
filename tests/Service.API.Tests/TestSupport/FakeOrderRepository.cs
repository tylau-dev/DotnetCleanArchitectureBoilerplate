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

    /// <inheritdoc />
    public Task<(IReadOnlyList<Order> Items, int TotalCount)> GetAllAsync(
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var all = orders.Values.OrderBy(o => o.CreatedAtUtc).ToList();
        var items = (IReadOnlyList<Order>)all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult((items, all.Count));
    }
}
