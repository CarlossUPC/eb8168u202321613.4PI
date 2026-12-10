using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Domain.Model.Entities;

namespace FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>Configures the Operations persistence model.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class OperationsContextConfiguration
{
    /// <summary>Applies Student and Assignment mappings.</summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyOperationsConfiguration(
        this ModelBuilder builder)
    {
        builder.Entity<Student>(entity =>
        {
            entity.HasKey(student => student.Id);

            entity.Property(student => student.Id)
                .ValueGeneratedOnAdd();

            entity.Property(student => student.FirstName)
                .IsRequired();

            entity.Property(student => student.LastName)
                .IsRequired();

            entity.Property(student => student.DistrictId)
                .IsRequired();

            entity.Property(student => student.ParentId)
                .IsRequired();

            entity.HasIndex(student => student.ParentId);
        });

        builder.Entity<Assignment>(entity =>
        {
            entity.HasKey(assignment => assignment.Id);

            entity.Property(assignment => assignment.Id)
                .ValueGeneratedOnAdd();

            entity.Property(assignment => assignment.StudentId)
                .IsRequired();

            entity.Property(assignment => assignment.BusId)
                .IsRequired();

            entity.Property(assignment => assignment.AssignedAt)
                .HasColumnType("datetime(6)")
                .IsRequired();

            entity.HasOne<Student>()
                .WithOne()
                .HasForeignKey<Assignment>(
                    assignment => assignment.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(assignment => assignment.StudentId)
                .IsUnique();

            entity.HasIndex(assignment => assignment.BusId);
        });
    }
}