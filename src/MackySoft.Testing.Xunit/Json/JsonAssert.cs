using System.Text.Json;
using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.Json;

/// <summary> Provides xUnit assertions for JSON values and documents. </summary>
public static class JsonAssert
{
    /// <summary> Creates a fluent assertion rooted at one JSON element. </summary>
    /// <param name="root"> The element to inspect. </param>
    /// <returns> A fluent JSON assertion. </returns>
    /// <exception cref="XunitException">
    /// Thrown when an object in <paramref name="root" /> contains a duplicate property name.
    /// </exception>
    public static JsonAssertion For (JsonElement root)
    {
        JsonObjectPropertyUniquenessAssert.AssertUnique(root);
        return new JsonAssertion(root);
    }

    /// <summary> Parses and returns a JSON object whose source text spans more than one line. </summary>
    /// <param name="jsonText"> JSON text that spans more than one line and has an object root. </param>
    /// <returns> The parsed document. The caller owns and must dispose it. </returns>
    /// <exception cref="XunitException">
    /// Thrown when <paramref name="jsonText" /> is <see langword="null" />, empty, whitespace, single-line,
    /// invalid JSON, or does not have an object root.
    /// </exception>
    public static JsonDocument ParseMultilineObject (string jsonText)
    {
        if (string.IsNullOrWhiteSpace(jsonText))
        {
            throw new XunitException("JSON text must not be empty.");
        }

        string trimmed = jsonText.Trim();
        string[] lines = trimmed.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length <= 1)
        {
            throw new XunitException("JSON text must span more than one line.");
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(trimmed);
        }
        catch (JsonException exception)
        {
            throw new XunitException($"JSON text is invalid. {exception.Message}");
        }

        if (document.RootElement.ValueKind != JsonValueKind.Object)
        {
            document.Dispose();
            throw new XunitException("JSON root must be an object.");
        }

        return document;
    }
}
