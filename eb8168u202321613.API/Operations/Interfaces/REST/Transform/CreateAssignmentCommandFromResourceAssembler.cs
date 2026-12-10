using FirstStudent.API.Operations.Domain.Model.Commands;
using FirstStudent.API.Operations.Interfaces.REST.Resources;

namespace FirstStudent.API.Operations.Interfaces.REST.Transform;

/// <summary>Assembles assignment registration commands.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class CreateAssignmentCommandFromResourceAssembler
{
    /// <summary>Transforms a resource and route identifier into a command.</summary>
    /// <param name="resource">The registration resource.</param>
    /// <param name="busId">The bus identifier from the route.</param>
    /// <returns>The registration command.</returns>
    public static CreateAssignmentCommand ToCommandFromResource(
        CreateAssignmentResource resource, int busId) =>
        new(resource.StudentId, busId);
}