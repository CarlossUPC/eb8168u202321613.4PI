using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.Queries;

namespace FirstStudent.API.Assets.Application.Services;

/// <summary>Defines bus query operations.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IBusQueryService
{
    /// <summary>Retrieves a bus by its identifier.</summary>
    /// <param name="query">The bus query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The bus or null if not found.</returns>
    Task<Bus?> Handle(
        GetBusByIdQuery query,
        CancellationToken cancellationToken = default);
}