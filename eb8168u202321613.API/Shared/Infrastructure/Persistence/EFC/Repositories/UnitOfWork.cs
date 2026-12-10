using System.Data;
using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Shared.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Persists changes and coordinates transactions.</summary>
/// <param name="context">The shared database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    /// <inheritdoc />
    public async Task CompleteAsync(
        CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TResult> ExecuteSerializableAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, cancellationToken);

        var result = await operation(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }
}