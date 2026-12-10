using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.ValueObjects;
using FirstStudent.API.Shared.Domain.Repositories;

namespace FirstStudent.API.Assets.Domain.Repositories;

/// <summary>Defines bus persistence operations.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IBusRepository : IBaseRepository<Bus>
{
    /// <summary>Checks whether a vehicle plate is registered.</summary>
    /// <param name="vehiclePlate">The vehicle plate.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the plate exists.</returns>
    Task<bool> ExistsByVehiclePlateAsync(
        VehiclePlate vehiclePlate,
        CancellationToken cancellationToken = default);
}