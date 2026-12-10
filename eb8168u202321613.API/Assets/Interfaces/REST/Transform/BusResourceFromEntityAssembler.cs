using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Interfaces.REST.Resources;

namespace FirstStudent.API.Assets.Interfaces.REST.Transform;

/// <summary>Assembles bus response resources.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class BusResourceFromEntityAssembler
{
    /// <summary>Transforms a bus into a response resource.</summary>
    /// <param name="entity">The bus aggregate.</param>
    /// <returns>The corresponding resource.</returns>
    public static BusResource ToResourceFromEntity(Bus entity) => new(
        entity.Id,
        entity.VehiclePlate.Value,
        entity.FuelTankType.ToString(),
        entity.DistrictId,
        entity.TotalSeats);
}