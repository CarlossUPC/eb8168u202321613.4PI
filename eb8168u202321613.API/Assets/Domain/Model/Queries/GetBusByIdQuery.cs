namespace FirstStudent.API.Assets.Domain.Model.Queries;

/// <summary>Represents a query to retrieve a bus.</summary>
/// <param name="BusId">The bus identifier.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public record GetBusByIdQuery(int BusId);