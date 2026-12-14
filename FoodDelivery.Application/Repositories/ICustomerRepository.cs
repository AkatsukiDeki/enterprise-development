using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий клиентов.
/// </summary>
public interface ICustomerRepository : IRepository<Customer>
{
    /// <summary>
    /// Проверяет, есть ли у клиента заказы.
    /// </summary>
    public Task<bool> HasOrdersAsync(int id, CancellationToken ct = default);
}
