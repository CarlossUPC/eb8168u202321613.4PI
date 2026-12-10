using FirstStudent.API.Operations.Domain.Model.Entities;
using FirstStudent.API.Shared.Domain.Repositories;

namespace FirstStudent.API.Operations.Domain.Repositories;

/// <summary>Defines student persistence operations.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IStudentRepository : IBaseRepository<Student>
{
}