using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория заказов.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class OrderRepository(FoodDeliveryDbContext dbContext)
    : EfRepositoryBase<Order>(dbContext), IOrderRepository
{
    /// <inheritdoc/>
    public override async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default)
        => await Set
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
    public override Task<Order?> GetByIdAsync(int id, CancellationToken ct = default)
        => Set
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
    public async Task AddRangeAsync(IEnumerable<Order> orders, CancellationToken ct = default)
    {
        Set.AddRange(orders);
        await DbContext.SaveChangesAsync(ct);
    }
}
