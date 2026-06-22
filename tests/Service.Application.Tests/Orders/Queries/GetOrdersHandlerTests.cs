using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Service.Application.Orders.Dtos;
using Service.Application.Orders.Mappings;
using Service.Application.Orders.Queries;
using Service.Domain.Orders;
using Service.Domain.Orders.ValueObjects;

namespace Service.Application.Tests.Orders.Queries;

public sealed class GetOrdersHandlerTests
{
    private static IMapper CreateMapper()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<OrderMappingProfile>(), NullLoggerFactory.Instance);

        return configuration.CreateMapper();
    }

    [Fact]
    public async Task Should_ReturnMappedPage_When_OrdersExist()
    {
        var order1 = Order.Create(CustomerId.New(), new Address("1 First St", "City", "00001", "USA"));
        var order2 = Order.Create(CustomerId.New(), new Address("2 Second St", "City", "00002", "USA"));
        var order3 = Order.Create(CustomerId.New(), new Address("3 Third St", "City", "00003", "USA"));

        var pageItems = (IReadOnlyList<Order>)[order1, order2];
        const int totalCount = 3;

        var orderRepository = new Mock<IOrderRepository>();
        orderRepository
            .Setup(repo => repo.GetAllAsync(1, 2, It.IsAny<CancellationToken>()))
            .ReturnsAsync((pageItems, totalCount));

        var handler = new GetOrdersHandler(orderRepository.Object, CreateMapper());

        var result = await handler.Handle(new GetOrdersQuery(1, 2), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(1, result.Page);
        Assert.Equal(2, result.PageSize);
    }

    [Fact]
    public async Task Should_ReturnEmptyPage_When_NoOrdersExist()
    {
        var emptyItems = (IReadOnlyList<Order>)[];

        var orderRepository = new Mock<IOrderRepository>();
        orderRepository
            .Setup(repo => repo.GetAllAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((emptyItems, 0));

        var handler = new GetOrdersHandler(orderRepository.Object, CreateMapper());

        var result = await handler.Handle(new GetOrdersQuery(1, 10), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }
}
