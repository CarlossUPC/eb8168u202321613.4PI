using Humanizer;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>Provides database naming utilities.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class StringExtensions
{
    /// <summary>Converts a name to snake_case.</summary>
    /// <param name="text">Original name.</param>
    /// <returns>The snake_case name.</returns>
    public static string ToSnakeCase(this string text) =>
        text.Underscore().ToLowerInvariant();

    /// <summary>Pluralizes a table name.</summary>
    /// <param name="text">Original name.</param>
    /// <returns>The plural name.</returns>
    public static string ToPlural(this string text) =>
        text.Pluralize(false);
}