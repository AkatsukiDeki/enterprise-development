using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория аналитических запросов.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class AnalyticsRepository(FoodDeliveryDbContext dbContext) : IAnalyticsRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<int>> GetTop5RestaurantIdsAsync(CancellationToken ct = default)
        => await dbContext.Orders
            .GroupBy(o => EF.Property<int>(o, "RestaurantId"))
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Take(5)
            .Select(g => g.Key)
            .ToListAsync(ct);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<int>> GetFastestOrderIdsAsync(CancellationToken ct = default)
    {
        var minSeconds = await dbContext.Orders
            .Where(o => o.DeliveredAt != null)
            .Select(o => (int?)EF.Functions.DateDiffSecond(o.CreatedAt, o.DeliveredAt!.Value))
            .MinAsync(ct);

        if (!minSeconds.HasValue)
        {
            return [];
        }

        return await dbContext.Orders
            .Where(o => o.DeliveredAt != null
                && EF.Functions.DateDiffSecond(o.CreatedAt, o.DeliveredAt.Value) == minSeconds.Value)
            .Select(o => o.Id)
            .ToListAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<int>> GetCustomerIdsByRestaurantAsync(int restaurantId, CancellationToken ct = default)
        => await dbContext.Orders
            .Where(o => EF.Property<int>(o, "RestaurantId") == restaurantId)
            .Select(o => o.Customer)
            .Distinct()
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ThenBy(c => c.Patronymic)
            .Select(c => c.Id)
            .ToListAsync(ct);

    /// <inheritdoc/>
    public async Task<(int OrdersCount, decimal TotalAmount)> GetCategoryStatsAsync(
        int categoryId,
        DateTime periodStart,
        DateTime periodEnd,
        CancellationToken ct = default)
    {
        var stats = await dbContext.Orders
            .Where(o => o.CreatedAt >= periodStart && o.CreatedAt <= periodEnd)
            .SelectMany(o => o.Items, (o, i) => new
            {
                OrderId = o.Id,
                CategoryId = EF.Property<int>(i.Dish, "CategoryId"),
                SubTotal = i.Quantity * i.Dish.Price
            })
            .Where(x => x.CategoryId == categoryId)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                OrdersCount = g.Select(x => x.OrderId).Distinct().Count(),
                TotalAmount = g.Sum(x => x.SubTotal)
            })
            .FirstOrDefaultAsync(ct);

        return stats is null ? (0, 0m) : (stats.OrdersCount, stats.TotalAmount);
    }

    /// <inheritdoc/>
    public async Task<(Customer Customer, decimal TotalSpent)?> GetTopSpendingCustomerAsync(CancellationToken ct = default)
    {
        var top = await dbContext.Orders
            .SelectMany(o => o.Items, (o, i) => new
            {
                CustomerId = EF.Property<int>(o, "CustomerId"),
                SubTotal = i.Quantity * i.Dish.Price
            })
            .GroupBy(x => x.CustomerId)
            .Select(g => new
            {
                CustomerId = g.Key,
                TotalSpent = g.Sum(x => x.SubTotal)
            })
            .OrderByDescending(x => x.TotalSpent)
            .FirstOrDefaultAsync(ct);

        if (top is null)
        {
            return null;
        }

        var customer = await dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == top.CustomerId, ct);

        return customer is null ? null : (customer, top.TotalSpent);
    }
}
