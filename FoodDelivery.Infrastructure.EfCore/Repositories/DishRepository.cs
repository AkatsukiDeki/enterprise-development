using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория блюд.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class DishRepository(FoodDeliveryDbContext dbContext)
    : EfRepositoryBase<Dish>(dbContext), IDishRepository
{
    /// <inheritdoc/>
    public override async Task<IReadOnlyList<Dish>> GetAllAsync(CancellationToken ct = default)
        => await Set
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.Restaurant)
            .ToListAsync(ct);

    /// <inheritdoc/>
    public override Task<Dish?> GetByIdAsync(int id, CancellationToken ct = default)
        => Set
            .Include(d => d.Category)
            .Include(d => d.Restaurant)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Dish>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
        => ids.Count == 0
            ? []
            : await Set
                .Include(d => d.Restaurant)
                .Where(d => ids.Contains(d.Id))
                .ToListAsync(ct);

    /// <inheritdoc/>
    public Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default)
        => DbContext.OrderItems.AnyAsync(i => EF.Property<int>(i, "DishId") == id, ct);
}
