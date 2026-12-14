using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория клиентов.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class CustomerRepository(FoodDeliveryDbContext dbContext) : ICustomerRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken ct = default)
        => await dbContext.Customers.AsNoTracking().ToListAsync(ct);

    /// <inheritdoc/>
    public Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default)
        => dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Customer>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
        => ids.Count == 0
            ? []
            : await dbContext.Customers.Where(c => ids.Contains(c.Id)).ToListAsync(ct);

    /// <inheritdoc/>
    public Task<bool> HasOrdersAsync(int id, CancellationToken ct = default)
        => dbContext.Orders.AnyAsync(o => EF.Property<int>(o, "CustomerId") == id, ct);

    /// <inheritdoc/>
    public async Task AddAsync(Customer customer, CancellationToken ct = default)
    {
        dbContext.Customers.Add(customer);
        await dbContext.SaveChangesAsync(ct);
    }

    /// <inheritdoc/>
    public Task SaveChangesAsync(CancellationToken ct = default)
        => dbContext.SaveChangesAsync(ct);

    /// <inheritdoc/>
    public async Task RemoveAsync(Customer customer, CancellationToken ct = default)
    {
        dbContext.Customers.Remove(customer);
        await dbContext.SaveChangesAsync(ct);
    }
}
