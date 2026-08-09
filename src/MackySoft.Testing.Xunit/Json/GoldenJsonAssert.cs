using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.Json;

/// <summary> Asserts exact JSON text contracts with syntax validation and focused mismatch diagnostics. </summary>
public static class GoldenJsonAssert
{
    /// <summary> Compares actual JSON with a UTF-8 golden file that has no byte-order mark. </summary>
    /// <param name="expectedJsonPath"> The golden file path. </param>
    /// <param name="actualJson"> The actual JSON text. </param>
    public static void EqualFile (string expectedJsonPath, string actualJson)
    {
        string expectedJson = JsonFileReader.ReadUtf8WithoutByteOrderMark(expectedJsonPath);
        Equal(expectedJson, actualJson, expectedJsonPath);
    }

    /// <summary> Compares valid JSON texts exactly, including whitespace, property order, and line endings. </summary>
    /// <param name="expectedJson"> The exact expected JSON text. </param>
    /// <param name="actualJson"> The actual JSON text. </param>
    /// <param name="expectedJsonPath"> An optional diagnostic path for the expected text. </param>
    public static void Equal (string expectedJson, string actualJson, string? expectedJsonPath = null)
    {
        ArgumentNullException.ThrowIfNull(expectedJson);
        ArgumentNullException.ThrowIfNull(actualJson);

        JsonSyntaxAssert.ValidExpectedGoldenJson(expectedJson, expectedJsonPath);
        JsonSyntaxAssert.ValidActualJson(actualJson);

        if (!string.Equals(expectedJson, actualJson, StringComparison.Ordinal))
        {
            TextDifference difference = TextDifference.Between(expectedJson, actualJson);
            throw new XunitException(GoldenJsonMismatchMessageBuilder.Build(expectedJsonPath, difference));
        }
    }
}
