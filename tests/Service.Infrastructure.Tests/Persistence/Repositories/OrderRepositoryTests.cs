using Service.Domain.Orders;
using Service.Domain.Orders.ValueObjects;
using Service.Infrastructure.Persistence.Repositories;
using Service.Infrastructure.Tests.TestSupport;

namespace Service.Infrastructure.Tests.Persistence.Repositories;

public sealed class OrderRepositoryTests
{
    [Fact]
    public async Task Should_ReturnNull_When_OrderDoesNotExist()
    {
        using var factory = new SqliteApplicationDbContextFactory();
        using var context = factory.CreateContext();
        var repository = new OrderRepository(context);

        var result = await repository.GetByIdAsync(OrderId.New());

        Assert.Null(result);
    }

    [Fact]
    public async Task Should_ReturnOrderWithItems_When_OrderExists()
    {
        using var factory = new SqliteApplicationDbContextFactory();

        var order = Order.Create(CustomerId.New(), new Address("1 Test St", "Testville", "00000", "USA"));
        order.AddItem(ProductId.New(), "Widget", new Money(5.00m, "USD"), 3);

        using (var seedContext = factory.CreateContext())
        {
            var seedRepository = new OrderRepository(seedContext);
            await seedRepository.AddAsync(order);
            await seedContext.SaveChangesAsync();
        }

        using var readContext = factory.CreateContext();
        var readRepository = new OrderRepository(readContext);
        var result = await readRepository.GetByIdAsync(order.Id);

        Assert.NotNull(result);
        Assert.Equal(order.Id, result.Id);
        Assert.Single(result.Items);
        Assert.Equal("Widget", result.Items.First().ProductName);
    }

    [Fact]
    public async Task Should_ReturnTrue_When_OrderExists()
    {
        using var factory = new SqliteApplicationDbContextFactory();

        var order = Order.Create(CustomerId.New(), new Address("1 Test St", "Testville", "00000", "USA"));

        using (var seedContext = factory.CreateContext())
        {
            await seedContext.Orders.AddAsync(order);
            await seedContext.SaveChangesAsync();
        }

        using var readContext = factory.CreateContext();
        var readRepository = new OrderRepository(readContext);

        Assert.True(await readRepository.ExistsAsync(order.Id));
    }

    [Fact]
    public async Task Should_ReturnFalse_When_OrderDoesNotExist()
    {
        using var factory = new SqliteApplicationDbContextFactory();
        using var context = factory.CreateContext();
        var repository = new OrderRepository(context);

        Assert.False(await repository.ExistsAsync(OrderId.New()));
    }

    [Fact]
    public async Task Should_ReturnEmptyPage_When_NoOrdersExist()
    {
        using var factory = new SqliteApplicationDbContextFactory();
        using var context = factory.CreateContext();
        var repository = new OrderRepository(context);

        var (items, totalCount) = await repository.GetAllAsync(1, 10);

        Assert.Empty(items);
        Assert.Equal(0, totalCount);
    }

    [Fact]
    public async Task Should_ReturnPagedOrders_When_OrdersExist()
    {
        using var factory = new SqliteApplicationDbContextFactory();

        var order1 = Order.Create(CustomerId.New(), new Address("1 First St", "City", "00001", "USA"));
        var order2 = Order.Create(CustomerId.New(), new Address("2 Second St", "City", "00002", "USA"));
        var order3 = Order.Create(CustomerId.New(), new Address("3 Third St", "City", "00003", "USA"));

        using (var seedContext = factory.CreateContext())
        {
            var seedRepository = new OrderRepository(seedContext);
            await seedRepository.AddAsync(order1);
            await seedRepository.AddAsync(order2);
            await seedRepository.AddAsync(order3);
            await seedContext.SaveChangesAsync();
        }

        using var readContext = factory.CreateContext();
        var readRepository = new OrderRepository(readContext);

        var (items, totalCount) = await readRepository.GetAllAsync(1, 2);

        Assert.Equal(2, items.Count);
        Assert.Equal(3, totalCount);
    }
}
