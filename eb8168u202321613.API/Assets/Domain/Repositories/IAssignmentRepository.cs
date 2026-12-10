using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Shared.Domain.Repositories;

namespace FirstStudent.API.Operations.Domain.Repositories;

/// <summary>Defines assignment persistence operations.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IAssignmentRepository : IBaseRepository<Assignment>
{
    /// <summary>Checks whether a student already has an assignment.</summary>
    /// <param name="studentId">The student identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if an assignment exists.</returns>
    Task<bool> ExistsByStudentIdAsync(
        int studentId,
        CancellationToken cancellationToken = default);

    /// <summary>Checks whether a family member is assigned to another bus.</summary>
    /// <param name="parentId">The parent identifier.</param>
    /// <param name="busId">The requested bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a conflicting family assignment exists.</returns>
    Task<bool> ExistsByParentIdInOtherBusAsync(
        int parentId,
        int busId,
        CancellationToken cancellationToken = default);

    /// <summary>Counts assignments for a bus.</summary>
    /// <param name="busId">The bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of assigned students.</returns>
    Task<int> CountByBusIdAsync(
        int busId,
        CancellationToken cancellationToken = default);
}