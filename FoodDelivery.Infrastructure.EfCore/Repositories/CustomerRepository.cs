using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория клиентов.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class CustomerRepository(FoodDeliveryDbContext dbContext)
    : EfRepositoryBase<Customer>(dbContext), ICustomerRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Customer>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
        => ids.Count == 0
            ? []
            : await Set.Where(c => ids.Contains(c.Id)).ToListAsync(ct);

    /// <inheritdoc/>
    public Task<bool> HasOrdersAsync(int id, CancellationToken ct = default)
        => DbContext.Orders.AnyAsync(o => EF.Property<int>(o, "CustomerId") == id, ct);
}
