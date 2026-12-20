namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Базовый асинхронный контракт CRUD-репозитория сущности.
/// </summary>
/// <typeparam name="TEntity">Тип доменной сущности.</typeparam>
public interface IRepository<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Возвращает все сущности.
    /// </summary>
    public Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает сущность по идентификатору.
    /// </summary>
    public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Добавляет новую сущность и сохраняет изменения.
    /// </summary>
    public Task AddAsync(TEntity entity, CancellationToken ct = default);

    /// <summary>
    /// Сохраняет изменения отслеживаемых сущностей.
    /// </summary>
    public Task SaveChangesAsync(CancellationToken ct = default);

    /// <summary>
    /// Удаляет сущность и сохраняет изменения.
    /// </summary>
    public Task RemoveAsync(TEntity entity, CancellationToken ct = default);
}
