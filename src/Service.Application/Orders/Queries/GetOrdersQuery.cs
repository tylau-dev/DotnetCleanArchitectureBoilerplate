using AutoMapper;
using FluentValidation;
using MediatR;
using Service.Application.Common.Dtos;
using Service.Application.Common.Messaging;
using Service.Application.Orders.Dtos;
using Service.Domain.Orders;

namespace Service.Application.Orders.Queries;

/// <summary>
/// Query that retrieves a paginated list of all orders, ordered by creation date ascending.
/// </summary>
/// <param name="Page">The 1-based page number to retrieve.</param>
/// <param name="PageSize">The maximum number of items to include on the page.</param>
public sealed record GetOrdersQuery(int Page, int PageSize) : IQuery<PagedResultDto<OrderDto>>;

/// <summary>
/// Validates <see cref="GetOrdersQuery"/> instances.
/// </summary>
public sealed class GetOrdersValidator : AbstractValidator<GetOrdersQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetOrdersValidator"/> class.
    /// </summary>
    public GetOrdersValidator()
    {
        RuleFor(query => query.Page).GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize).GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize).LessThanOrEqualTo(100);
    }
}

/// <summary>
/// Handles <see cref="GetOrdersQuery"/> by retrieving a paginated page of orders and mapping
/// them to <see cref="OrderDto"/> instances.
/// </summary>
public sealed class GetOrdersHandler : IRequestHandler<GetOrdersQuery, PagedResultDto<OrderDto>>
{
    private readonly IOrderRepository orderRepository;
    private readonly IMapper mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetOrdersHandler"/> class.
    /// </summary>
    /// <param name="orderRepository">The repository used to load the requested page of orders.</param>
    /// <param name="mapper">The mapper used to project <see cref="Order"/> instances onto <see cref="OrderDto"/> instances.</param>
    public GetOrdersHandler(IOrderRepository orderRepository, IMapper mapper)
    {
        this.orderRepository = orderRepository;
        this.mapper = mapper;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await orderRepository.GetAllAsync(request.Page, request.PageSize, cancellationToken).ConfigureAwait(false);

        return new PagedResultDto<OrderDto>
        {
            Items = mapper.Map<IReadOnlyCollection<OrderDto>>(items),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize,
        };
    }
}
