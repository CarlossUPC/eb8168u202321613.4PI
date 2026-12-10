using FirstStudent.API.Operations.Application.Errors;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Domain.Model.Commands;
using FirstStudent.API.Shared.Application.Patterns;

namespace FirstStudent.API.Operations.Application.Services;

/// <summary>Defines assignment command operations.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IAssignmentCommandService
{
    /// <summary>Handles an assignment registration command.</summary>
    /// <param name="command">The registration command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The registered assignment or an expected error.</returns>
    Task<Result<Assignment, CreateAssignmentError>> Handle(
        CreateAssignmentCommand command,
        CancellationToken cancellationToken = default);
}