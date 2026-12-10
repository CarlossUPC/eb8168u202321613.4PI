using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Operations.Domain.Model.Entities;

namespace FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Configuration.Seeders;

/// <summary>Initializes the required student records.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class StudentSeeder
{
    private static readonly (
        int Id,
        string FirstName,
        string LastName,
        int DistrictId,
        int ParentId)[] students =
    [
        (1, "Emma", "Smith", 1, 101),
        (2, "Liam", "Smith", 1, 101),
        (3, "Olivia", "Johnson", 1, 102),
        (4, "Noah", "Johnson", 1, 102),
        (5, "Ava", "Wilson", 2, 103),
        (6, "James", "Wilson", 2, 103),
        (7, "Sophia", "Anderson", 2, 104),
        (8, "William", "Anderson", 2, 104),
        (9, "Isabella", "Jackson", 3, 105),
        (10, "Lucas", "Jackson", 3, 105)
    ];

    /// <summary>Seeds missing students synchronously.</summary>
    /// <param name="context">The database context.</param>
    public static void Seed(DbContext context)
    {
        foreach (var data in students)
        {
            if (context.Set<Student>()
                .Any(s => s.Id == data.Id))
                continue;

            context.Set<Student>().Add(
                Student.CreateSeed(
                    data.Id,
                    data.FirstName,
                    data.LastName,
                    data.DistrictId,
                    data.ParentId));
        }

        context.SaveChanges();
    }

    /// <summary>Seeds missing students asynchronously.</summary>
    /// <param name="context">The database context.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The asynchronous seeding operation.</returns>
    public static async Task SeedAsync(
        DbContext context,
        CancellationToken cancellationToken)
    {
        foreach (var data in students)
        {
            if (await context.Set<Student>()
                .AnyAsync(
                    s => s.Id == data.Id,
                    cancellationToken))
                continue;

            context.Set<Student>().Add(
                Student.CreateSeed(
                    data.Id,
                    data.FirstName,
                    data.LastName,
                    data.DistrictId,
                    data.ParentId));
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}