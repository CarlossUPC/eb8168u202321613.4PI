using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Domain.Model.Entities;
using FirstStudent.API.Operations.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Implements assignment persistence operations.</summary>
/// <param name="context">The database context.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class AssignmentRepository(AppDbContext context)
    : BaseRepository<Assignment>(context), IAssignmentRepository
{
    /// <inheritdoc />
    public Task<bool> ExistsByStudentIdAsync(
        int studentId,
        CancellationToken cancellationToken = default) =>
        Context.Set<Assignment>().AnyAsync(
            a => a.StudentId == studentId,
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsByParentIdInOtherBusAsync(
        int parentId,
        int busId,
        CancellationToken cancellationToken = default)
    {
        var query =
            from assignment in Context.Set<Assignment>()
            join student in Context.Set<Student>()
                on assignment.StudentId equals student.Id
            where student.ParentId == parentId
                  && assignment.BusId != busId
            select assignment.Id;

        return query.AnyAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> CountByBusIdAsync(
        int busId,
        CancellationToken cancellationToken = default) =>
        Context.Set<Assignment>().CountAsync(
            a => a.BusId == busId,
            cancellationToken);
}