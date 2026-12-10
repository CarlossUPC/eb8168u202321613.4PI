using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.ValueObjects;

namespace FirstStudent.API.Assets.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>Configures the Assets persistence model.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class AssetsContextConfiguration
{
    /// <summary>Applies Bus mappings.</summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyAssetsConfiguration(
        this ModelBuilder builder)
    {
        builder.Entity<Bus>(entity =>
        {
            entity.HasKey(bus => bus.Id);

            entity.Property(bus => bus.Id)
                .ValueGeneratedOnAdd();

            entity.Property(bus => bus.VehiclePlate)
                .HasConversion(
                    plate => plate.Value,
                    value => new VehiclePlate(value))
                .HasMaxLength(8)
                .IsRequired();

            entity.HasIndex(bus => bus.VehiclePlate)
                .IsUnique();

            entity.Property(bus => bus.FuelTankType)
                .HasConversion<string>()
                .HasMaxLength(1)
                .IsRequired();

            entity.Property(bus => bus.DistrictId)
                .IsRequired();

            entity.Property(bus => bus.TotalSeats)
                .IsRequired();
        });
    }
}