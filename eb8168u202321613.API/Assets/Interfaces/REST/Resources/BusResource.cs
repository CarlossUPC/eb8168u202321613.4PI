namespace FirstStudent.API.Assets.Interfaces.REST.Resources;

/// <summary>Represents public bus information.</summary>
/// <param name="Id">The bus identifier.</param>
/// <param name="VehiclePlate">The vehicle plate.</param>
/// <param name="FuelTankType">The fuel tank type.</param>
/// <param name="DistrictId">The district identifier.</param>
/// <param name="TotalSeats">The seating capacity.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record BusResource(
    int Id,
    string VehiclePlate,
    string FuelTankType,
    int DistrictId,
    int TotalSeats);