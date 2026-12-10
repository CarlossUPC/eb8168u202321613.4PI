using FirstStudent.API.Assets.Application.Acl;
using FirstStudent.API.Operations.Application.OutboundServices;

namespace FirstStudent.API.Operations.Application.Internal.OutboundServices.Acl;

/// <summary>Adapts Assets capabilities for Operations.</summary>
/// <param name="assetsContextFacade">The public Assets facade.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class ExternalAssetsService(IAssetsContextFacade assetsContextFacade)
    : IExternalAssetsService
{
    /// <inheritdoc />
    public Task<int?> FetchBusCapacityAsync(
        int busId,
        CancellationToken cancellationToken = default) =>
        assetsContextFacade.FetchBusTotalSeatsByIdAsync(
            busId, cancellationToken);
}