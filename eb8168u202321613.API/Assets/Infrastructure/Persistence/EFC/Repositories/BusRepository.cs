using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.ValueObjects;
using FirstStudent.API.Assets.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace FirstStudent.API.Assets.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Implements bus persistence operations.</summary>
/// <param name="context">The database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class BusRepository(AppDbContext context)
    : BaseRepository<Bus>(context), IBusRepository
{
    /// <inheritdoc />
    public Task<bool> ExistsByVehiclePlateAsync(
        VehiclePlate vehiclePlate,
        CancellationToken cancellationToken = default) =>
        Context.Set<Bus>().AnyAsync(
            bus => bus.VehiclePlate == vehiclePlate,
            cancellationToken);
}