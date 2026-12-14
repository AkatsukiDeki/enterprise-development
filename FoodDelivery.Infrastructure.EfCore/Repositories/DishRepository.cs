using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория блюд.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class DishRepository(FoodDeliveryDbContext dbContext) : IDishRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Dish>> GetAllAsync(CancellationToken ct = default)
        => await dbContext.Dishes
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.Restaurant)
            .ToListAsync(ct);

    /// <inheritdoc/>
    public Task<Dish?> GetByIdAsync(int id, CancellationToken ct = default)
        => dbContext.Dishes
            .Include(d => d.Category)
            .Include(d => d.Restaurant)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Dish>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
        => ids.Count == 0
            ? []
            : await dbContext.Dishes
                .Include(d => d.Restaurant)
                .Where(d => ids.Contains(d.Id))
                .ToListAsync(ct);

    /// <inheritdoc/>
    public Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default)
        => dbContext.OrderItems.AnyAsync(i => EF.Property<int>(i, "DishId") == id, ct);

    /// <inheritdoc/>
    public async Task AddAsync(Dish dish, CancellationToken ct = default)
    {
        dbContext.Dishes.Add(dish);
        await dbContext.SaveChangesAsync(ct);
    }

    /// <inheritdoc/>
    public Task SaveChangesAsync(CancellationToken ct = default)
        => dbContext.SaveChangesAsync(ct);

    /// <inheritdoc/>
    public async Task RemoveAsync(Dish dish, CancellationToken ct = default)
    {
        dbContext.Dishes.Remove(dish);
        await dbContext.SaveChangesAsync(ct);
    }
}
