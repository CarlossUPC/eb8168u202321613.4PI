using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Interfaces.REST.Resources;

namespace FirstStudent.API.Operations.Interfaces.REST.Transform;

/// <summary>Assembles assignment response resources.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class AssignmentResourceFromEntityAssembler
{
    /// <summary>Transforms an assignment into a response resource.</summary>
    /// <param name="entity">The assignment aggregate.</param>
    /// <returns>The corresponding resource.</returns>
    public static AssignmentResource ToResourceFromEntity(Assignment entity) =>
        new(entity.Id, entity.StudentId, entity.BusId, entity.AssignedAt);
}