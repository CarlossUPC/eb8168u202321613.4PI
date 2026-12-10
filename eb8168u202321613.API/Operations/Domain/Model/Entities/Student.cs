namespace FirstStudent.API.Operations.Domain.Model.Entities;

/// <summary>Represents a student in the Operations bounded context.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class Student
{
    /// <summary>Gets the student identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the first name.</summary>
    public string FirstName { get; private set; }

    /// <summary>Gets the last name.</summary>
    public string LastName { get; private set; }

    /// <summary>Gets the district identifier.</summary>
    public int DistrictId { get; private set; }

    /// <summary>Gets the parent identifier.</summary>
    public int ParentId { get; private set; }

    private Student()
    {
        FirstName = null!;
        LastName = null!;
    }

    /// <summary>Creates a student with valid data.</summary>
    /// <param name="firstName">The first name.</param>
    /// <param name="lastName">The last name.</param>
    /// <param name="districtId">The district identifier.</param>
    /// <param name="parentId">The parent identifier.</param>
    public Student(
        string firstName,
        string lastName,
        int districtId,
        int parentId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

        if (districtId is < 1 or > 3)
            throw new ArgumentOutOfRangeException(
                nameof(districtId),
                "District identifier must be 1, 2 or 3.");

        FirstName = firstName;
        LastName = lastName;
        DistrictId = districtId;
        ParentId = parentId;
    }

    /// <summary>Creates a student with a predefined seed identifier.</summary>
    /// <param name="id">The seed identifier.</param>
    /// <param name="firstName">The first name.</param>
    /// <param name="lastName">The last name.</param>
    /// <param name="districtId">The district identifier.</param>
    /// <param name="parentId">The parent identifier.</param>
    /// <returns>The student to seed.</returns>
    public static Student CreateSeed(
        int id,
        string firstName,
        string lastName,
        int districtId,
        int parentId)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));

        return new Student(
            firstName,
            lastName,
            districtId,
            parentId)
        {
            Id = id
        };
    }
}