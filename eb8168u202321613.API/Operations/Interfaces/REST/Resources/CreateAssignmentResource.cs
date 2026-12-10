using System.ComponentModel.DataAnnotations;

namespace FirstStudent.API.Operations.Interfaces.REST.Resources;

/// <summary>Represents assignment registration data.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record CreateAssignmentResource
{
    /// <summary>Gets the student identifier.</summary>
    [Range(1, int.MaxValue)]
    public int StudentId { get; init; }
}