using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория категорий блюд.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class CategoryRepository(FoodDeliveryDbContext dbContext)
    : EfRepositoryBase<Category>(dbContext), ICategoryRepository
{
    /// <inheritdoc/>
    public Task<bool> ExistsAsync(int id, CancellationToken ct = default)
        => Set.AnyAsync(c => c.Id == id, ct);

    /// <inheritdoc/>
    public Task<bool> HasDishesAsync(int id, CancellationToken ct = default)
        => DbContext.Dishes.AnyAsync(d => EF.Property<int>(d, "CategoryId") == id, ct);
}
