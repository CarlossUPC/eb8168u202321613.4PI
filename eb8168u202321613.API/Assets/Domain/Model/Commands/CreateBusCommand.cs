namespace FirstStudent.API.Assets.Domain.Model.Commands;

/// <summary>Represents a bus registration command.</summary>
/// <param name="VehiclePlate">The vehicle plate.</param>
/// <param name="FuelTankType">The requested fuel tank type.</param>
/// <param name="DistrictId">The district identifier.</param>
/// <param name="TotalSeats">The seating capacity.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record CreateBusCommand(
    string VehiclePlate,
    string FuelTankType,
    int DistrictId,
    int TotalSeats);