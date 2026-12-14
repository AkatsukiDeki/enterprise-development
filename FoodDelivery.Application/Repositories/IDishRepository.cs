using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий блюд.
/// </summary>
public interface IDishRepository
{
    /// <summary>
    /// Возвращает все блюда вместе с категорией и рестораном.
    /// </summary>
    public Task<IReadOnlyList<Dish>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает блюдо по идентификатору вместе с категорией и рестораном.
    /// </summary>
    public Task<Dish?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Возвращает отслеживаемые блюда по набору идентификаторов вместе с рестораном.
    /// </summary>
    public Task<IReadOnlyList<Dish>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default);

    /// <summary>
    /// Проверяет, используется ли блюдо в существующих заказах.
    /// </summary>
    public Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Добавляет новое блюдо и сохраняет изменения.
    /// </summary>
    public Task AddAsync(Dish dish, CancellationToken ct = default);

    /// <summary>
    /// Сохраняет изменения отслеживаемого блюда.
    /// </summary>
    public Task SaveChangesAsync(CancellationToken ct = default);

    /// <summary>
    /// Удаляет блюдо и сохраняет изменения.
    /// </summary>
    public Task RemoveAsync(Dish dish, CancellationToken ct = default);
}
