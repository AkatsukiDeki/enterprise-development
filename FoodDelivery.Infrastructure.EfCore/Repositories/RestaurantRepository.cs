using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория ресторанов.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class RestaurantRepository(FoodDeliveryDbContext dbContext) : IRestaurantRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Restaurant>> GetAllAsync(CancellationToken ct = default)
        => await dbContext.Restaurants.AsNoTracking().ToListAsync(ct);

    /// <inheritdoc/>
    public Task<Restaurant?> GetByIdAsync(int id, CancellationToken ct = default)
        => dbContext.Restaurants.FirstOrDefaultAsync(r => r.Id == id, ct);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Restaurant>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
        => ids.Count == 0
            ? []
            : await dbContext.Restaurants.Where(r => ids.Contains(r.Id)).ToListAsync(ct);

    /// <inheritdoc/>
    public Task<bool> ExistsAsync(int id, CancellationToken ct = default)
        => dbContext.Restaurants.AnyAsync(r => r.Id == id, ct);

    /// <inheritdoc/>
    public async Task<bool> HasDishesOrOrdersAsync(int id, CancellationToken ct = default)
        => await dbContext.Dishes.AnyAsync(d => EF.Property<int>(d, "RestaurantId") == id, ct)
            || await dbContext.Orders.AnyAsync(o => EF.Property<int>(o, "RestaurantId") == id, ct);

    /// <inheritdoc/>
    public async Task AddAsync(Restaurant restaurant, CancellationToken ct = default)
    {
        dbContext.Restaurants.Add(restaurant);
        await dbContext.SaveChangesAsync(ct);
    }

    /// <inheritdoc/>
    public Task SaveChangesAsync(CancellationToken ct = default)
        => dbContext.SaveChangesAsync(ct);

    /// <inheritdoc/>
    public async Task RemoveAsync(Restaurant restaurant, CancellationToken ct = default)
    {
        dbContext.Restaurants.Remove(restaurant);
        await dbContext.SaveChangesAsync(ct);
    }
}
