using Microsoft.AspNetCore.Mvc;
using FirstStudent.API.Assets.Application.Errors;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Shared.Application.Patterns;

namespace FirstStudent.API.Assets.Interfaces.REST.Transform;

/// <summary>Assembles HTTP responses from bus registration outcomes.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class ActionResultFromCreateBusResultAssembler
{
    /// <summary>Maps a registration outcome to an HTTP response.</summary>
    /// <param name="result">The application result.</param>
    /// <param name="controller">The REST controller.</param>
    /// <param name="getActionName">The action for the Location header.</param>
    /// <returns>The HTTP action result.</returns>
    public static ActionResult ToActionResultFromCreateBusResult(
        Result<Bus, CreateBusError> result,
        ControllerBase controller,
        string getActionName) => result switch
    {
        Result<Bus, CreateBusError>.Success success =>
            controller.CreatedAtAction(
                getActionName,
                new { id = success.Value.Id },
                BusResourceFromEntityAssembler
                    .ToResourceFromEntity(success.Value)),

        Result<Bus, CreateBusError>.Failure failure =>
            failure.Error switch
            {
                CreateBusError.InvalidVehiclePlate =>
                    controller.Problem(
                        statusCode: 400,
                        detail: "Vehicle plate must match ABC-1234."),

                CreateBusError.DuplicateVehiclePlate =>
                    controller.Problem(
                        statusCode: 409,
                        detail: "The vehicle plate is already registered."),

                CreateBusError.InvalidFuelTankType =>
                    controller.Problem(
                        statusCode: 400,
                        detail: "Fuel tank type must be A, B, C or D."),

                CreateBusError.InvalidDistrictId =>
                    controller.Problem(
                        statusCode: 400,
                        detail: "District identifier must be 1, 2 or 3."),

                CreateBusError.InvalidTotalSeats =>
                    controller.Problem(
                        statusCode: 400,
                        detail: "Total seats must be between 20 and 40."),

                _ => controller.Problem(
                    statusCode: 500,
                    detail: "An unexpected error occurred.")
            },

        _ => controller.Problem(
            statusCode: 500,
            detail: "An unexpected error occurred.")
    };
}