using FoodDelivery.Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// Базовый дженерик-репозиторий EF Core для CRUD-операций.
/// </summary>
/// <typeparam name="TEntity">Тип доменной сущности.</typeparam>
/// <param name="dbContext">Контекст базы данных.</param>
public abstract class EfRepositoryBase<TEntity>(FoodDeliveryDbContext dbContext) : IRepository<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Контекст базы данных EF Core.
    /// </summary>
    protected FoodDeliveryDbContext DbContext { get; } = dbContext;

    /// <summary>
    /// Набор сущностей текущего типа.
    /// </summary>
    protected DbSet<TEntity> Set => DbContext.Set<TEntity>();

    /// <inheritdoc/>
    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        => await Set.AsNoTracking().ToListAsync(ct);

    /// <inheritdoc/>
    public virtual async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        => await Set.FindAsync([id], ct);

    /// <inheritdoc/>
    public async Task AddAsync(TEntity entity, CancellationToken ct = default)
    {
        Set.Add(entity);
        await DbContext.SaveChangesAsync(ct);
    }

    /// <inheritdoc/>
    public Task SaveChangesAsync(CancellationToken ct = default)
        => DbContext.SaveChangesAsync(ct);

    /// <inheritdoc/>
    public async Task RemoveAsync(TEntity entity, CancellationToken ct = default)
    {
        Set.Remove(entity);
        await DbContext.SaveChangesAsync(ct);
    }
}
