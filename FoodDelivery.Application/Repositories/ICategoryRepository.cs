using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий категорий блюд.
/// </summary>
public interface ICategoryRepository : IRepository<Category>
{
    /// <summary>
    /// Проверяет существование категории.
    /// </summary>
    public Task<bool> ExistsAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Проверяет, ссылаются ли блюда на указанную категорию.
    /// </summary>
    public Task<bool> HasDishesAsync(int id, CancellationToken ct = default);
}
