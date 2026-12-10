namespace FirstStudent.API.Shared.Domain.Repositories;

/// <summary>Defines the persistence coordination contract.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IUnitOfWork
{
    /// <summary>Saves pending changes.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The asynchronous save operation.</returns>
    Task CompleteAsync(
        CancellationToken cancellationToken = default);
}