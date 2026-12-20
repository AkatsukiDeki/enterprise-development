using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория ресторанов.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class RestaurantRepository(FoodDeliveryDbContext dbContext)
    : EfRepositoryBase<Restaurant>(dbContext), IRestaurantRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Restaurant>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
        => ids.Count == 0
            ? []
            : await Set.Where(r => ids.Contains(r.Id)).ToListAsync(ct);

    /// <inheritdoc/>
    public Task<bool> ExistsAsync(int id, CancellationToken ct = default)
        => Set.AnyAsync(r => r.Id == id, ct);

    /// <inheritdoc/>
    public async Task<bool> HasDishesOrOrdersAsync(int id, CancellationToken ct = default)
        => await DbContext.Dishes.AnyAsync(d => EF.Property<int>(d, "RestaurantId") == id, ct)
            || await DbContext.Orders.AnyAsync(o => EF.Property<int>(o, "RestaurantId") == id, ct);
}
