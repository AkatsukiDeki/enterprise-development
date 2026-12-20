using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using MapsterMapper;
using Microsoft.Extensions.Logging;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис управления заказами.
/// </summary>
/// <param name="orderRepository">Репозиторий заказов.</param>
/// <param name="customerRepository">Репозиторий клиентов.</param>
/// <param name="restaurantRepository">Репозиторий ресторанов.</param>
/// <param name="dishRepository">Репозиторий блюд.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
/// <param name="logger">Логгер сервиса заказов.</param>
public sealed class OrderService(
    IOrderRepository orderRepository,
    ICustomerRepository customerRepository,
    IRestaurantRepository restaurantRepository,
    IDishRepository dishRepository,
    IMapper mapper,
    ILogger<OrderService> logger) : IOrderService
{
    private static readonly DateTime MinValidOrderDate = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<OrderDto>> GetAll(CancellationToken ct = default)
    {
        var orders = await orderRepository.GetAllAsync(ct);
        return orders.Select(mapper.Map<OrderDto>).ToList();
    }

    /// <inheritdoc/>
    public async Task<OrderDto> Get(int id, CancellationToken ct = default)
    {
        var order = await orderRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Order with Id {id} not found");

        return mapper.Map<OrderDto>(order);
    }

    /// <inheritdoc/>
    public async Task<OrderDto> Create(OrderCreateUpdateDto dto, CancellationToken ct = default)
    {
        var (customer, restaurant, items) = await ResolveAndValidateAsync(dto, ct);

        var order = mapper.Map<Order>(dto);
        order.Customer = customer;
        order.Restaurant = restaurant;
        order.Items = items;

        await orderRepository.AddAsync(order, ct);
        return mapper.Map<OrderDto>(order);
    }

    /// <inheritdoc/>
    public async Task<OrderDto> Update(int id, OrderCreateUpdateDto dto, CancellationToken ct = default)
    {
        var order = await orderRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Order with Id {id} not found");

        var (customer, restaurant, items) = await ResolveAndValidateAsync(dto, ct);

        mapper.Map(dto, order);
        order.Customer = customer;
        order.Restaurant = restaurant;
        order.Items = items;

        await orderRepository.SaveChangesAsync(ct);
        return mapper.Map<OrderDto>(order);
    }

    /// <inheritdoc/>
    public async Task Delete(int id, CancellationToken ct = default)
    {
        var order = await orderRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Order with Id {id} not found");

        await orderRepository.RemoveAsync(order, ct);
    }

    /// <inheritdoc/>
    public async Task ReceiveOrdersAsync(IList<OrderCreateUpdateDto> orders, CancellationToken ct = default)
    {
        if (orders.Count == 0)
        {
            return;
        }

        var customerIds = orders.Select(o => o.CustomerId).Distinct().ToArray();
        var restaurantIds = orders.Select(o => o.RestaurantId).Distinct().ToArray();
        var dishIds = orders
            .Where(o => o.Items is not null)
            .SelectMany(o => o.Items)
            .Select(i => i.DishId)
            .Distinct()
            .ToArray();

        var customers = (await customerRepository.GetByIdsAsync(customerIds, ct)).ToDictionary(c => c.Id);
        var restaurants = (await restaurantRepository.GetByIdsAsync(restaurantIds, ct)).ToDictionary(r => r.Id);
        var dishes = (await dishRepository.GetByIdsAsync(dishIds, ct)).ToDictionary(d => d.Id);

        var validOrders = new List<Order>(orders.Count);
        var skipped = 0;

        foreach (var dto in orders)
        {
            if (!TryBuildValidOrder(dto, customers, restaurants, dishes, out var order, out var reason))
            {
                skipped++;
                logger.LogWarning(
                    "Skipping invalid incoming order (CustomerId={CustomerId}, RestaurantId={RestaurantId}): {Reason}",
                    dto.CustomerId,
                    dto.RestaurantId,
                    reason);
                continue;
            }

            validOrders.Add(order!);
        }

        if (validOrders.Count > 0)
        {
            await orderRepository.AddRangeAsync(validOrders, ct);
        }

        logger.LogInformation(
            "Processed incoming order batch: {Accepted} accepted, {Skipped} skipped out of {Total}.",
            validOrders.Count,
            skipped,
            orders.Count);
    }

    private bool TryBuildValidOrder(
        OrderCreateUpdateDto dto,
        Dictionary<int, Customer> customers,
        Dictionary<int, Restaurant> restaurants,
        Dictionary<int, Dish> dishes,
        out Order? order,
        out string? reason)
    {
        order = null;

        if (!customers.TryGetValue(dto.CustomerId, out var customer))
        {
            reason = $"Customer with Id {dto.CustomerId} does not exist.";
            return false;
        }

        if (!restaurants.TryGetValue(dto.RestaurantId, out var restaurant))
        {
            reason = $"Restaurant with Id {dto.RestaurantId} does not exist.";
            return false;
        }

        if (dto.CreatedAt < MinValidOrderDate)
        {
            reason = $"Order creation time {dto.CreatedAt:O} is out of valid range.";
            return false;
        }

        if (dto.DeliveredAt.HasValue && dto.DeliveredAt.Value < dto.CreatedAt)
        {
            reason = "Delivery time cannot be earlier than order creation time.";
            return false;
        }

        if (dto.Items is null || dto.Items.Count == 0)
        {
            reason = "Order must contain at least one item.";
            return false;
        }

        var items = new List<OrderItem>(dto.Items.Count);
        foreach (var itemDto in dto.Items)
        {
            if (itemDto.Quantity <= 0)
            {
                reason = $"Item quantity must be positive (got {itemDto.Quantity}).";
                return false;
            }

            if (!dishes.TryGetValue(itemDto.DishId, out var dish))
            {
                reason = $"Dish with Id {itemDto.DishId} does not exist.";
                return false;
            }

            if (dish.Restaurant.Id != restaurant.Id)
            {
                reason = $"Dish {dish.Id} ('{dish.Name}') does not belong to restaurant {restaurant.Id} ('{restaurant.Name}').";
                return false;
            }

            var orderItem = mapper.Map<OrderItem>(itemDto);
            orderItem.Dish = dish;
            items.Add(orderItem);
        }

        order = mapper.Map<Order>(dto);
        order.Customer = customer;
        order.Restaurant = restaurant;
        order.Items = items;
        reason = null;
        return true;
    }

    private async Task<(Customer Customer, Restaurant Restaurant, List<OrderItem> Items)> ResolveAndValidateAsync(
        OrderCreateUpdateDto dto,
        CancellationToken ct)
    {
        if (dto.DeliveredAt.HasValue && dto.DeliveredAt.Value < dto.CreatedAt)
        {
            throw new ArgumentException("Delivery time cannot be earlier than order creation time.");
        }

        var customer = await customerRepository.GetByIdAsync(dto.CustomerId, ct)
            ?? throw new KeyNotFoundException($"Customer with Id {dto.CustomerId} not found");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId, ct)
            ?? throw new KeyNotFoundException($"Restaurant with Id {dto.RestaurantId} not found");

        var dishIds = dto.Items.Select(i => i.DishId).Distinct().ToArray();
        var dishes = (await dishRepository.GetByIdsAsync(dishIds, ct)).ToDictionary(d => d.Id);

        var items = new List<OrderItem>(dto.Items.Count);
        foreach (var itemDto in dto.Items)
        {
            if (!dishes.TryGetValue(itemDto.DishId, out var dish))
            {
                throw new KeyNotFoundException($"Dish with Id {itemDto.DishId} not found");
            }

            if (dish.Restaurant.Id != restaurant.Id)
            {
                throw new ArgumentException($"Dish '{dish.Name}' does not belong to restaurant '{restaurant.Name}'.");
            }

            var orderItem = mapper.Map<OrderItem>(itemDto);
            orderItem.Dish = dish;
            items.Add(orderItem);
        }

        return (customer, restaurant, items);
    }
}
