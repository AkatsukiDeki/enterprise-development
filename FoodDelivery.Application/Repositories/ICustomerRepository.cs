using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий клиентов.
/// </summary>
public interface ICustomerRepository : IRepository<Customer>
{
    /// <summary>
    /// Возвращает отслеживаемых клиентов по набору идентификаторов.
    /// </summary>
    public Task<IReadOnlyList<Customer>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default);

    /// <summary>
    /// Проверяет, есть ли у клиента заказы.
    /// </summary>
    public Task<bool> HasOrdersAsync(int id, CancellationToken ct = default);
}
