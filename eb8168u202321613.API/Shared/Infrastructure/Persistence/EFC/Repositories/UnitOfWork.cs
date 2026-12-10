using FirstStudent.API.Shared.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Persists pending changes through the shared context.</summary>
/// <param name="context">Database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class UnitOfWork(AppDbContext context)
    : IUnitOfWork
{
    /// <inheritdoc />
    public async Task CompleteAsync(
        CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}