using FirstStudent.API.Operations.Domain.Model.Entities;
using FirstStudent.API.Operations.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Implements student persistence operations.</summary>
/// <param name="context">The database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class StudentRepository(AppDbContext context)
    : BaseRepository<Student>(context), IStudentRepository
{
}