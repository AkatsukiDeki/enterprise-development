using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий заказов.
/// </summary>
public interface IOrderRepository : IRepository<Order>
{
    /// <summary>
    /// Добавляет пакет заказов и сохраняет изменения.
    /// </summary>
    public Task AddRangeAsync(IEnumerable<Order> orders, CancellationToken ct = default);
}
