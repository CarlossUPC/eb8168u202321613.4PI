using FirstStudent.API.Assets.Domain.Model.ValueObjects;
using FirstStudent.API.Shared.Domain.Model.Aggregates.Internal;

namespace FirstStudent.API.Assets.Domain.Model.Aggregates;

/// <summary>Represents a bus in the Assets bounded context.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class Bus : AggregateRoot
{
    /// <summary>Gets the vehicle plate.</summary>
    public VehiclePlate VehiclePlate { get; private set; }

    /// <summary>Gets the fuel tank type.</summary>
    public EFuelTankType FuelTankType { get; private set; }

    /// <summary>Gets the district identifier.</summary>
    public int DistrictId { get; private set; }

    /// <summary>Gets the total number of seats.</summary>
    public int TotalSeats { get; private set; }

    private Bus()
    {
        VehiclePlate = null!;
    }

    /// <summary>Creates a bus with valid registration data.</summary>
    /// <param name="vehiclePlate">The vehicle plate.</param>
    /// <param name="fuelTankType">The fuel tank type.</param>
    /// <param name="districtId">The district identifier.</param>
    /// <param name="totalSeats">The seating capacity.</param>
    public Bus(
        VehiclePlate vehiclePlate,
        EFuelTankType fuelTankType,
        int districtId,
        int totalSeats)
    {
        ArgumentNullException.ThrowIfNull(vehiclePlate);

        if (!Enum.IsDefined(fuelTankType))
            throw new ArgumentException(
                "Invalid fuel tank type.",
                nameof(fuelTankType));

        if (districtId is < 1 or > 3)
            throw new ArgumentOutOfRangeException(
                nameof(districtId),
                "District identifier must be 1, 2 or 3.");

        if (totalSeats is < 20 or > 40)
            throw new ArgumentOutOfRangeException(
                nameof(totalSeats),
                "Total seats must be between 20 and 40.");

        VehiclePlate = vehiclePlate;
        FuelTankType = fuelTankType;
        DistrictId = districtId;
        TotalSeats = totalSeats;
    }
}