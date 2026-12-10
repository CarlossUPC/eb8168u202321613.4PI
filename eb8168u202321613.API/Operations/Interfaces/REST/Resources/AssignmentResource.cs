namespace FirstStudent.API.Operations.Interfaces.REST.Resources;

/// <summary>Represents public assignment information.</summary>
/// <param name="Id">The assignment identifier.</param>
/// <param name="StudentId">The student identifier.</param>
/// <param name="BusId">The bus identifier.</param>
/// <param name="AssignedAt">The assignment timestamp in UTC.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record AssignmentResource(
    int Id,
    int StudentId,
    int BusId,
    DateTime AssignedAt);