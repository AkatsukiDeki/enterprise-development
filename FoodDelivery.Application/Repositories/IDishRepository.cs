using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий блюд.
/// </summary>
public interface IDishRepository : IRepository<Dish>
{
    /// <summary>
    /// Возвращает отслеживаемые блюда по набору идентификаторов вместе с рестораном.
    /// </summary>
    public Task<IReadOnlyList<Dish>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default);

    /// <summary>
    /// Проверяет, используется ли блюдо в существующих заказах.
    /// </summary>
    public Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default);
}
