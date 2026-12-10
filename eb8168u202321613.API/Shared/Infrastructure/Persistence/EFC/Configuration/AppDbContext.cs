using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Infrastructure.Persistence.EFC.Configuration.Extensions;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Configuration.Extensions;
using FirstStudent.API.Shared.Domain.Model.Aggregates.Internal;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>Represents the FIRSTstudent database context.</summary>
/// <param name="options">The database context options.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class AppDbContext(
    DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(
        DbContextOptionsBuilder builder)
    {
        base.OnConfiguring(builder);

        builder.AddCreatedUpdatedInterceptor();
    }

    /// <inheritdoc />
    protected override void OnModelCreating(
        ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyAssetsConfiguration();
        builder.ApplyOperationsConfiguration();

        ConfigureAudit(builder.Entity<Bus>());
        ConfigureAudit(builder.Entity<Assignment>());

        builder.Entity<Assignment>()
            .HasOne<Bus>()
            .WithMany()
            .HasForeignKey(assignment => assignment.BusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.UseSnakeCaseNamingConvention();
    }

    private static void ConfigureAudit<T>(
        EntityTypeBuilder<T> entity)
        where T : AggregateRoot
    {
        var converter =
            new ValueConverter<DateTimeOffset, DateTime>(
                value => value.UtcDateTime,
                value => new DateTimeOffset(
                    DateTime.SpecifyKind(
                        value,
                        DateTimeKind.Utc)));

        entity.Property(item => item.CreatedAt)
            .HasConversion(converter)
            .HasColumnType("datetime(6)");

        entity.Property(item => item.UpdatedAt)
            .HasConversion(converter)
            .HasColumnType("datetime(6)");
    }
}