using FirstStudent.API.Assets.Application.Services;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.Queries;
using FirstStudent.API.Assets.Domain.Repositories;

namespace FirstStudent.API.Assets.Application.Internal.QueryServices;

/// <summary>Handles bus retrieval queries.</summary>
/// <param name="busRepository">The bus repository.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class BusQueryService(IBusRepository busRepository)
    : IBusQueryService
{
    /// <inheritdoc />
    public Task<Bus?> Handle(
        GetBusByIdQuery query,
        CancellationToken cancellationToken = default) =>
        busRepository.FindByIdAsync(
            query.BusId, cancellationToken);
}