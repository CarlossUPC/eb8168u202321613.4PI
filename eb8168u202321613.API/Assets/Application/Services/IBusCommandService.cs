using FirstStudent.API.Assets.Application.Errors;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.Commands;
using FirstStudent.API.Shared.Application.Patterns;

namespace FirstStudent.API.Assets.Application.Services;

/// <summary>Defines bus command operations.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IBusCommandService
{
    /// <summary>Handles a bus registration command.</summary>
    /// <param name="command">The registration command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The registered bus or an expected error.</returns>
    Task<Result<Bus, CreateBusError>> Handle(
        CreateBusCommand command,
        CancellationToken cancellationToken = default);
}