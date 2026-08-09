using System.Text.Json;
using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.Json;

internal static class JsonSyntaxAssert
{
    public static void ValidExpectedGoldenJson (string json, string? expectedJsonPath)
    {
        ValidJson(json, "Expected golden JSON", expectedJsonPath);
    }

    public static void ValidActualJson (string json)
    {
        ValidJson(json, "Actual JSON", expectedJsonPath: null);
    }

    private static void ValidJson (string json, string label, string? expectedJsonPath)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(json);
        }
        catch (JsonException exception)
        {
            string pathSegment = string.IsNullOrWhiteSpace(expectedJsonPath)
                ? string.Empty
                : $" path='{expectedJsonPath}'.";
            throw new XunitException($"{label} is invalid.{pathSegment} {exception.Message}");
        }
    }
}
