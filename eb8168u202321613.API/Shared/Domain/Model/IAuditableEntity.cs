namespace FirstStudent.API.Shared.Domain.Model;

/// <summary>Defines common audit timestamps.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public interface IAuditableEntity
{
    /// <summary>Gets or sets the creation timestamp.</summary>
    DateTimeOffset? CreatedAt { get; set; }

    /// <summary>Gets or sets the last update timestamp.</summary>
    DateTimeOffset? UpdatedAt { get; set; }
}