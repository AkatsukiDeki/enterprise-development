using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория заказов.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class OrderRepository(FoodDeliveryDbContext dbContext) : IOrderRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default)
        => await dbContext.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Restaurant)
            .Include(o => o.Items)
                .ThenInclude(i => i.Dish)
                    .ThenInclude(d => d.Category)
            .Include(o => o.Items)
                .ThenInclude(i => i.Dish)
                    .ThenInclude(d => d.Restaurant)
            .AsSplitQuery()
            .ToListAsync(ct);

    /// <inheritdoc/>
    public Task<Order?> GetByIdAsync(int id, CancellationToken ct = default)
        => dbContext.Orders
            .Include(o => o.Customer)
            .Include(o => o.Restaurant)
            .Include(o => o.Items)
                .ThenInclude(i => i.Dish)
                    .ThenInclude(d => d.Category)
            .Include(o => o.Items)
                .ThenInclude(i => i.Dish)
                    .ThenInclude(d => d.Restaurant)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    /// <inheritdoc/>
    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(ct);
    }

    /// <inheritdoc/>
    public async Task AddRangeAsync(IEnumerable<Order> orders, CancellationToken ct = default)
    {
        dbContext.Orders.AddRange(orders);
        await dbContext.SaveChangesAsync(ct);
    }

    /// <inheritdoc/>
    public Task SaveChangesAsync(CancellationToken ct = default)
        => dbContext.SaveChangesAsync(ct);

    /// <inheritdoc/>
    public async Task RemoveAsync(Order order, CancellationToken ct = default)
    {
        dbContext.Orders.Remove(order);
        await dbContext.SaveChangesAsync(ct);
    }
}
