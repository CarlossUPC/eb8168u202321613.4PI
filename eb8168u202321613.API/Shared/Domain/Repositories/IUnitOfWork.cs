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

    /// <summary>Executes an operation within a serializable transaction.</summary>
    /// <typeparam name="TResult">The operation result type.</typeparam>
    /// <param name="operation">The operation to execute.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The result after the transaction commits.</returns>
    Task<TResult> ExecuteSerializableAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default);
}