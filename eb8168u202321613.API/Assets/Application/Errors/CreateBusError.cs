namespace FirstStudent.API.Assets.Application.Errors;

/// <summary>Defines expected bus registration errors.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public enum CreateBusError
{
    /// <summary>The vehicle plate is invalid.</summary>
    InvalidVehiclePlate,

    /// <summary>The plate is already registered.</summary>
    DuplicateVehiclePlate,

    /// <summary>The fuel tank type is invalid.</summary>
    InvalidFuelTankType,

    /// <summary>The district identifier is invalid.</summary>
    InvalidDistrictId,

    /// <summary>The seating capacity is invalid.</summary>
    InvalidTotalSeats
}