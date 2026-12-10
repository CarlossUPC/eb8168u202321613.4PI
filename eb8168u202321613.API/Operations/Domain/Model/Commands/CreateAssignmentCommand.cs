namespace FirstStudent.API.Operations.Domain.Model.Commands;

/// <summary>Represents an assignment registration command.</summary>
/// <param name="StudentId">The student identifier.</param>
/// <param name="BusId">The bus identifier.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record CreateAssignmentCommand(int StudentId, int BusId);