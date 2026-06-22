using Microsoft.EntityFrameworkCore;
using Service.Domain.Orders;
using Service.Domain.Orders.ValueObjects;

namespace Service.Infrastructure.Persistence.Repositories;

/// <summary>
/// Entity Framework Core implementation of <see cref="IOrderRepository"/>.
/// </summary>
public sealed class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="OrderRepository"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to access <see cref="Order"/> aggregates.</param>
    public OrderRepository(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <inheritdoc />
    public Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default)
        => dbContext.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
        => await dbContext.Orders.AddAsync(order, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public Task<bool> ExistsAsync(OrderId id, CancellationToken cancellationToken = default)
        => dbContext.Orders.AnyAsync(order => order.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<(IReadOnlyList<Order> Items, int TotalCount)> GetAllAsync(
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var totalCount = await dbContext.Orders.CountAsync(cancellationToken).ConfigureAwait(false);
        var items = await dbContext.Orders
            .Include(order => order.Items)
            .OrderBy(order => order.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return (items, totalCount);
    }
}
