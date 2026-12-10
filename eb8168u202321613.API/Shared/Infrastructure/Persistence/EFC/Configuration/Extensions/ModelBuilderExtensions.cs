using Microsoft.EntityFrameworkCore;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>Provides relational naming conventions.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Pluralizes tables and converts relational names to snake_case.
    /// </summary>
    /// <param name="builder">EF Core model builder.</param>
    public static void UseSnakeCaseNamingConvention(
        this ModelBuilder builder)
    {
        foreach (var entity in builder.Model.GetEntityTypes())
        {
            var tableName = entity.GetTableName();

            if (!string.IsNullOrEmpty(tableName))
                entity.SetTableName(
                    tableName.ToPlural().ToSnakeCase());

            foreach (var property in entity.GetProperties())
            {
                var name = property.GetColumnName();

                if (!string.IsNullOrEmpty(name))
                    property.SetColumnName(name.ToSnakeCase());
            }

            foreach (var key in entity.GetKeys())
            {
                var name = key.GetName();

                if (!string.IsNullOrEmpty(name))
                    key.SetName(name.ToSnakeCase());
            }

            foreach (var foreignKey in entity.GetForeignKeys())
            {
                var name = foreignKey.GetConstraintName();

                if (!string.IsNullOrEmpty(name))
                    foreignKey.SetConstraintName(name.ToSnakeCase());
            }

            foreach (var index in entity.GetIndexes())
            {
                var name = index.GetDatabaseName();

                if (!string.IsNullOrEmpty(name))
                    index.SetDatabaseName(name.ToSnakeCase());
            }
        }
    }
}