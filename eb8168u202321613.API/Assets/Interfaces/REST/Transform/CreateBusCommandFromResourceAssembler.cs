using FirstStudent.API.Assets.Domain.Model.Commands;
using FirstStudent.API.Assets.Interfaces.REST.Resources;

namespace FirstStudent.API.Assets.Interfaces.REST.Transform;

/// <summary>Assembles bus registration commands.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class CreateBusCommandFromResourceAssembler
{
    /// <summary>Transforms a resource into a command.</summary>
    /// <param name="resource">The registration resource.</param>
    /// <returns>The registration command.</returns>
    public static CreateBusCommand ToCommandFromResource(
        CreateBusResource resource) => new(
        resource.VehiclePlate,
        resource.FuelTankType,
        resource.DistrictId,
        resource.TotalSeats);
}