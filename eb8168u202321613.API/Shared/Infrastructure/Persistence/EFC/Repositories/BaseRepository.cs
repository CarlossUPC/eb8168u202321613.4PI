using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Shared.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Implements common EF Core persistence operations.</summary>
/// <typeparam name="TEntity">Entity type.</typeparam>
/// <param name="context">Database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class BaseRepository<TEntity>(
    AppDbContext context)
    : IBaseRepository<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Database context available to derived repositories.
    /// </summary>
    protected readonly AppDbContext Context = context;

    /// <inheritdoc />
    public async Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        await Context.Set<TEntity>()
            .AddAsync(entity, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TEntity?> FindByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>()
            .FindAsync([id], cancellationToken);
    }

    /// <inheritdoc />
    public void Update(TEntity entity)
    {
        Context.Set<TEntity>().Update(entity);
    }

    /// <inheritdoc />
    public void Remove(TEntity entity)
    {
        Context.Set<TEntity>().Remove(entity);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TEntity>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>()
            .ToListAsync(cancellationToken);
    }
}