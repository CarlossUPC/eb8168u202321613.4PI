using Microsoft.AspNetCore.Mvc;
using FirstStudent.API.Assets.Application.Services;
using FirstStudent.API.Assets.Domain.Model.Queries;
using FirstStudent.API.Assets.Interfaces.REST.Resources;
using FirstStudent.API.Assets.Interfaces.REST.Transform;

namespace FirstStudent.API.Assets.Interfaces.REST;

/// <summary>Exposes bus registration and retrieval operations.</summary>
/// <param name="busCommandService">The bus command service.</param>
/// <param name="busQueryService">The bus query service.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
[ApiController]
[Route("api/v1/[controller]")]
public class BusesController(
    IBusCommandService busCommandService,
    IBusQueryService busQueryService) : ControllerBase
{
    /// <summary>Registers a new bus.</summary>
    /// <param name="resource">The registration data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The registered bus or an HTTP error.</returns>
    [HttpPost]
    [ProducesResponseType(
        typeof(BusResource),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateBus(
        [FromBody] CreateBusResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateBusCommandFromResourceAssembler
            .ToCommandFromResource(resource);

        var result = await busCommandService.Handle(
            command, cancellationToken);

        return ActionResultFromCreateBusResultAssembler
            .ToActionResultFromCreateBusResult(
                result,
                this,
                nameof(GetBusById));
    }

    /// <summary>Retrieves a bus by its identifier.</summary>
    /// <param name="id">The bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The bus or an HTTP error.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(BusResource),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetBusById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return Problem(
                statusCode: 400,
                detail: "Bus identifier must be positive.");
        }

        var bus = await busQueryService.Handle(
            new GetBusByIdQuery(id),
            cancellationToken);

        if (bus is null)
        {
            return Problem(
                statusCode: 404,
                detail: "The requested bus was not found.");
        }

        return Ok(
            BusResourceFromEntityAssembler
                .ToResourceFromEntity(bus));
    }
}