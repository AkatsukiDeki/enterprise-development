using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий ресторанов.
/// </summary>
public interface IRestaurantRepository
{
    /// <summary>
    /// Возвращает все рестораны.
    /// </summary>
    public Task<IReadOnlyList<Restaurant>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает ресторан по идентификатору.
    /// </summary>
    public Task<Restaurant?> GetByIdAsync(int id, CancellationToken ct = default);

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

    /// <summary>
    /// Добавляет новый ресторан и сохраняет изменения.
    /// </summary>
    public Task AddAsync(Restaurant restaurant, CancellationToken ct = default);

    /// <summary>
    /// Сохраняет изменения отслеживаемого ресторана.
    /// </summary>
    public Task SaveChangesAsync(CancellationToken ct = default);

    /// <summary>
    /// Удаляет ресторан и сохраняет изменения.
    /// </summary>
    public Task RemoveAsync(Restaurant restaurant, CancellationToken ct = default);
}
