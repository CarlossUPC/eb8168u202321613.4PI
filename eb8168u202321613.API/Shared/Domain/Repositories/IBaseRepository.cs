namespace FirstStudent.API.Shared.Domain.Repositories;

/// <summary>Defines common persistence operations.</summary>
/// <typeparam name="TEntity">Entity type.</typeparam>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IBaseRepository<TEntity> where TEntity : class
{
    /// <summary>Adds an entity to the context.</summary>
    /// <param name="entity">Entity to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The asynchronous operation.</returns>
    Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    /// <summary>Finds an entity by its identifier.</summary>
    /// <param name="id">Entity identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The entity or null.</returns>
    Task<TEntity?> FindByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    /// <summary>Updates an entity.</summary>
    /// <param name="entity">Entity to update.</param>
    void Update(TEntity entity);

    /// <summary>Removes an entity.</summary>
    /// <param name="entity">Entity to remove.</param>
    void Remove(TEntity entity);

    /// <summary>Lists entities.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The entity collection.</returns>
    Task<IEnumerable<TEntity>> ListAsync(
        CancellationToken cancellationToken = default);
}