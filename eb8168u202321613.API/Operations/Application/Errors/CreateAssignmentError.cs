namespace FirstStudent.API.Operations.Application.Errors;

/// <summary>Defines expected assignment registration errors.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public enum CreateAssignmentError
{
    /// <summary>An identifier is not positive.</summary>
    InvalidIdentifier,

    /// <summary>The bus does not exist.</summary>
    BusNotFound,

    /// <summary>The student does not exist.</summary>
    StudentNotFound,

    /// <summary>The student already has an assignment.</summary>
    StudentAlreadyAssigned,

    /// <summary>A family member is assigned to another bus.</summary>
    FamilyAssignedToOtherBus,

    /// <summary>The bus has no available seats.</summary>
    BusCapacityExceeded,

    /// <summary>A concurrent operation prevented registration.</summary>
    ConcurrentAssignmentConflict
}