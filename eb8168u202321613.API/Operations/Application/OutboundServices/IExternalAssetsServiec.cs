namespace FirstStudent.API.Operations.Application.OutboundServices;

/// <summary>Defines the Assets capabilities required by Operations.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IExternalAssetsService
{
    /// <summary>Retrieves the capacity of an external bus.</summary>
    /// <param name="busId">The bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The capacity, or null if not found.</returns>
    Task<int?> FetchBusCapacityAsync(
        int busId,
        CancellationToken cancellationToken = default);
}