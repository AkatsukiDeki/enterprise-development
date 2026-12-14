using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий клиентов.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Возвращает всех клиентов.
    /// </summary>
    public Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает клиента по идентификатору.
    /// </summary>
    public Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Возвращает отслеживаемых клиентов по набору идентификаторов.
    /// </summary>
    public Task<IReadOnlyList<Customer>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default);

    /// <summary>
    /// Проверяет, есть ли у клиента заказы.
    /// </summary>
    public Task<bool> HasOrdersAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Добавляет нового клиента и сохраняет изменения.
    /// </summary>
    public Task AddAsync(Customer customer, CancellationToken ct = default);

    /// <summary>
    /// Сохраняет изменения отслеживаемого клиента.
    /// </summary>
    public Task SaveChangesAsync(CancellationToken ct = default);

    /// <summary>
    /// Удаляет клиента и сохраняет изменения.
    /// </summary>
    public Task RemoveAsync(Customer customer, CancellationToken ct = default);
}
