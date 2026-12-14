using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий блюд.
/// </summary>
public interface IDishRepository : IRepository<Dish>
{
    /// <summary>
    /// Проверяет, используется ли блюдо в существующих заказах.
    /// </summary>
    public Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default);
}
