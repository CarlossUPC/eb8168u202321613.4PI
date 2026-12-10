using System.Text.RegularExpressions;

namespace FirstStudent.API.Assets.Domain.Model.ValueObjects;

/// <summary>Represents a validated vehicle plate.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public sealed record VehiclePlate
{
    /// <summary>Gets the vehicle plate value.</summary>
    public string Value { get; }

    /// <summary>Creates a plate with a valid format.</summary>
    /// <param name="value">The vehicle plate.</param>
    /// <exception cref="ArgumentException">The plate is invalid.</exception>
    public VehiclePlate(string value)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !Regex.IsMatch(value, @"\A[A-Z]{3}-[0-9]{4}\z"))
        {
            throw new ArgumentException(
                "Vehicle plate must match the format ABC-1234.",
                nameof(value));
        }

        Value = value;
    }
}