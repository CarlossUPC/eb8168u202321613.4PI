using FirstStudent.API.Assets.Application.Acl;
using FirstStudent.API.Assets.Application.Services;
using FirstStudent.API.Assets.Domain.Model.Queries;

namespace FirstStudent.API.Assets.Interfaces.Acl;

/// <summary>Exposes bus capabilities to other contexts.</summary>
/// <param name="busQueryService">The bus query service.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class AssetsContextFacade(IBusQueryService busQueryService)
    : IAssetsContextFacade
{
    /// <inheritdoc />
    public async Task<int?> FetchBusTotalSeatsByIdAsync(
        int busId,
        CancellationToken cancellationToken = default)
    {
        var bus = await busQueryService.Handle(
            new GetBusByIdQuery(busId), cancellationToken);

        return bus?.TotalSeats;
    }
}