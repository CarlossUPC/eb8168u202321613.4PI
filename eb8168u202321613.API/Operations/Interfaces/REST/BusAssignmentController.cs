using Microsoft.AspNetCore.Mvc;
using FirstStudent.API.Operations.Application.Services;
using FirstStudent.API.Operations.Interfaces.REST.Resources;
using FirstStudent.API.Operations.Interfaces.REST.Transform;

namespace FirstStudent.API.Operations.Interfaces.REST;

/// <summary>Exposes student assignment registration.</summary>
/// <param name="assignmentCommandService">The assignment command service.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
[ApiController]
[Route("api/v1/buses/{busId:int}/assignments")]
public class BusAssignmentsController(
    IAssignmentCommandService assignmentCommandService) : ControllerBase
{
    /// <summary>Registers a student assignment to a bus.</summary>
    /// <param name="busId">The bus identifier from the route.</param>
    /// <param name="resource">The registration data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The registered assignment or an HTTP error.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(AssignmentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAssignment(
        [FromRoute] int busId,
        [FromBody] CreateAssignmentResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateAssignmentCommandFromResourceAssembler
            .ToCommandFromResource(resource, busId);

        var result = await assignmentCommandService.Handle(command, cancellationToken);

        return ActionResultFromCreateAssignmentResultAssembler
            .ToActionResultFromCreateAssignmentResult(result, this);
    }
}