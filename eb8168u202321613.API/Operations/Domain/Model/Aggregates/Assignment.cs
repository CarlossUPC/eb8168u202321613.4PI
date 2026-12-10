using FirstStudent.API.Shared.Domain.Model.Aggregates.Internal;

namespace FirstStudent.API.Operations.Domain.Model.Aggregates;

/// <summary>Represents a student assignment to a bus.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class Assignment : AggregateRoot
{
    /// <summary>Gets the student identifier.</summary>
    public int StudentId { get; private set; }

    /// <summary>Gets the bus identifier.</summary>
    public int BusId { get; private set; }

    /// <summary>Gets the assignment timestamp in UTC.</summary>
    public DateTime AssignedAt { get; private set; }

    private Assignment() { }

    /// <summary>Creates an assignment with the current timestamp.</summary>
    /// <param name="studentId">The student identifier.</param>
    /// <param name="busId">The bus identifier.</param>
    public Assignment(int studentId, int busId)
    {
        if (studentId <= 0)
            throw new ArgumentOutOfRangeException(nameof(studentId));

        if (busId <= 0)
            throw new ArgumentOutOfRangeException(nameof(busId));

        StudentId = studentId;
        BusId = busId;
        AssignedAt = DateTime.UtcNow;
    }
}