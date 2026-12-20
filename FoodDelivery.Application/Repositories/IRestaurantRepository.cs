using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий ресторанов.
/// </summary>
public interface IRestaurantRepository : IRepository<Restaurant>
{
    /// <summary>
    /// Возвращает отслеживаемые рестораны по набору идентификаторов.
    /// </summary>
    public Task<IReadOnlyList<Restaurant>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default);

    /// <summary>
    /// Проверяет существование ресторана.
    /// </summary>
    public Task<bool> ExistsAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Проверяет, ссылаются ли блюда или заказы на указанный ресторан.
    /// </summary>
    public Task<bool> HasDishesOrOrdersAsync(int id, CancellationToken ct = default);
}
