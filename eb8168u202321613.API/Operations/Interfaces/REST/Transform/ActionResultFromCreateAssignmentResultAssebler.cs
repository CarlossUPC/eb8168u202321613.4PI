using Microsoft.AspNetCore.Mvc;
using FirstStudent.API.Operations.Application.Errors;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Shared.Application.Patterns;

namespace FirstStudent.API.Operations.Interfaces.REST.Transform;

/// <summary>Assembles HTTP responses from assignment registration outcomes.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class ActionResultFromCreateAssignmentResultAssembler
{
    /// <summary>Converts a registration outcome into an HTTP response.</summary>
    /// <param name="result">The application result.</param>
    /// <param name="controller">The REST controller.</param>
    /// <returns>The corresponding HTTP action result.</returns>
    public static ActionResult ToActionResultFromCreateAssignmentResult(
        Result<Assignment, CreateAssignmentError> result,
        ControllerBase controller) => result switch
    {
        Result<Assignment, CreateAssignmentError>.Success success =>
            controller.StatusCode(
                StatusCodes.Status201Created,
                AssignmentResourceFromEntityAssembler.ToResourceFromEntity(success.Value)),

        Result<Assignment, CreateAssignmentError>.Failure failure =>
            failure.Error switch
            {
                CreateAssignmentError.InvalidIdentifier => controller.Problem(
                    statusCode: 400, detail: "Student and bus identifiers must be positive."),

                CreateAssignmentError.BusNotFound => controller.Problem(
                    statusCode: 404, detail: "The requested bus was not found."),

                CreateAssignmentError.StudentNotFound => controller.Problem(
                    statusCode: 404, detail: "The requested student was not found."),

                CreateAssignmentError.StudentAlreadyAssigned => controller.Problem(
                    statusCode: 409, detail: "The student already has an assignment."),

                CreateAssignmentError.FamilyAssignedToOtherBus => controller.Problem(
                    statusCode: 409, detail: "A family member is assigned to another bus."),

                CreateAssignmentError.BusCapacityExceeded => controller.Problem(
                    statusCode: 409, detail: "The bus has no available seats."),

                CreateAssignmentError.ConcurrentAssignmentConflict => controller.Problem(
                    statusCode: 409, detail: "A concurrent assignment prevented registration. Retry the request."),

                _ => controller.Problem(
                    statusCode: 500, detail: "An unexpected error occurred.")
            },

        _ => controller.Problem(
            statusCode: 500, detail: "An unexpected error occurred.")
    };
}