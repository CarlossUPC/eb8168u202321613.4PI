using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>Represents the application database context.</summary>
/// <param name="options">Database context options.</param>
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

        builder.UseSnakeCaseNamingConvention();
    }
}