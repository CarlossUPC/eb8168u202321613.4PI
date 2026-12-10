using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using FirstStudent.API.Assets.Application.Errors;
using FirstStudent.API.Assets.Application.Services;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.Commands;
using FirstStudent.API.Assets.Domain.Model.ValueObjects;
using FirstStudent.API.Assets.Domain.Repositories;
using FirstStudent.API.Shared.Application.Patterns;
using FirstStudent.API.Shared.Domain.Repositories;

namespace FirstStudent.API.Assets.Application.Internal.CommandServices;

/// <summary>Handles bus registration and uniqueness rules.</summary>
/// <param name="busRepository">The bus repository.</param>
/// <param name="unitOfWork">The persistence coordinator.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class BusCommandService(
    IBusRepository busRepository,
    IUnitOfWork unitOfWork) : IBusCommandService
{
    /// <inheritdoc />
    public async Task<Result<Bus, CreateBusError>> Handle(
        CreateBusCommand command,
        CancellationToken cancellationToken = default)
    {
        VehiclePlate plate;

        try
        {
            plate = new VehiclePlate(command.VehiclePlate);
        }
        catch (ArgumentException)
        {
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.InvalidVehiclePlate);
        }

        if (!Enum.TryParse<EFuelTankType>(
                command.FuelTankType, false, out var tank) ||
            !Enum.IsDefined(tank) ||
            tank.ToString() != command.FuelTankType)
        {
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.InvalidFuelTankType);
        }

        if (command.DistrictId is < 1 or > 3)
        {
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.InvalidDistrictId);
        }

        if (command.TotalSeats is < 20 or > 40)
        {
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.InvalidTotalSeats);
        }

        if (await busRepository.ExistsByVehiclePlateAsync(
                plate, cancellationToken))
        {
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.DuplicateVehiclePlate);
        }

        var bus = new Bus(
            plate,
            tank,
            command.DistrictId,
            command.TotalSeats);

        try
        {
            await busRepository.AddAsync(
                bus, cancellationToken);

            await unitOfWork.CompleteAsync(
                cancellationToken);
        }
        catch (DbUpdateException exception)
            when (IsDuplicateKeyViolation(exception))
        {
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.DuplicateVehiclePlate);
        }

        return new Result<Bus, CreateBusError>.Success(bus);
    }

    private static bool IsDuplicateKeyViolation(Exception exception)
    {
        for (Exception? current = exception;
             current is not null;
             current = current.InnerException)
        {
            if (current is MySqlException { Number: 1062 })
                return true;
        }

        return false;
    }
}