using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий заказов.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Возвращает все заказы со связанными сущностями и позициями.
    /// </summary>
    public Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает заказ по идентификатору со связанными сущностями и позициями.
    /// </summary>
    public Task<Order?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Добавляет новый заказ и сохраняет изменения.
    /// </summary>
    public Task AddAsync(Order order, CancellationToken ct = default);

    /// <summary>
    /// Добавляет пакет заказов и сохраняет изменения.
    /// </summary>
    public Task AddRangeAsync(IEnumerable<Order> orders, CancellationToken ct = default);

    /// <summary>
    /// Сохраняет изменения отслеживаемого заказа.
    /// </summary>
    public Task SaveChangesAsync(CancellationToken ct = default);

    /// <summary>
    /// Удаляет заказ и сохраняет изменения.
    /// </summary>
    public Task RemoveAsync(Order order, CancellationToken ct = default);
}
