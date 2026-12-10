using System.Text.RegularExpressions;

namespace FirstStudent.API.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

/// <summary>Provides REST route naming utilities.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static partial class StringExtensions
{
    /// <summary>Converts a name to kebab-case.</summary>
    /// <param name="text">Original name.</param>
    /// <returns>The kebab-case name.</returns>
    public static string ToKebabCase(this string text) =>
        KebabCaseRegex()
            .Replace(text, "-$1")
            .ToLowerInvariant();

    [GeneratedRegex("(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])")]
    private static partial Regex KebabCaseRegex();
}