using System.Reflection;
using System.Text.RegularExpressions;

namespace ApplicationMesApi.Data;

internal static class EmbeddedSql
{
    /// <summary>
    /// Loads an embedded SQL script. The resource name is the LogicalName
    /// configured in the project file.
    /// </summary>
    public static string Load(string resourceName)
    {
        var assembly = typeof(EmbeddedSql).Assembly;
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException(
                $"Embedded SQL resource '{resourceName}' was not found. " +
                $"Available resources: {string.Join(", ", assembly.GetManifestResourceNames())}");

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>
    /// Splits a script on batch separators (lines that contain only GO), so
    /// each CREATE PROCEDURE statement runs in its own batch.
    /// </summary>
    public static IEnumerable<string> SplitBatches(string script)
    {
        return Regex
            .Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
            .Where(batch => !string.IsNullOrWhiteSpace(batch));
    }
}
