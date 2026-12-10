namespace FirstStudent.API.Assets.Application.Acl;

/// <summary>Defines the public capabilities of Assets.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IAssetsContextFacade
{
    /// <summary>Retrieves the seating capacity of a bus.</summary>
    /// <param name="busId">The bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The capacity, or null if the bus does not exist.</returns>
    Task<int?> FetchBusTotalSeatsByIdAsync(
        int busId,
        CancellationToken cancellationToken = default);
}