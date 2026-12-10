using System.ComponentModel.DataAnnotations;

namespace FirstStudent.API.Assets.Interfaces.REST.Resources;

/// <summary>Represents the data required to register a bus.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record CreateBusResource
{
    /// <summary>Gets the vehicle plate.</summary>
    [Required]
    public string VehiclePlate { get; init; } = string.Empty;

    /// <summary>Gets the fuel tank type.</summary>
    [Required]
    public string FuelTankType { get; init; } = string.Empty;

    /// <summary>Gets the district identifier.</summary>
    [Range(1, 3)]
    public int DistrictId { get; init; }

    /// <summary>Gets the seating capacity.</summary>
    [Range(20, 40)]
    public int TotalSeats { get; init; }
}