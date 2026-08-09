using System.Text;

namespace MackySoft.Testing.Xunit.Json;

internal static class GoldenJsonMismatchMessageBuilder
{
    public static string Build (string? expectedJsonPath, TextDifference difference)
    {
        StringBuilder builder = new();
        builder.AppendLine("Golden JSON mismatch.");
        builder.AppendLine($"path='{FormatPath(expectedJsonPath)}'");
        builder.AppendLine($"firstDifferenceIndex={difference.FirstDifferenceIndex}");
        builder.AppendLine($"line={difference.Line}");
        builder.AppendLine($"column={difference.Column}");
        builder.AppendLine($"expectedChar='{FormatChar(difference.ExpectedChar)}'");
        builder.AppendLine($"actualChar='{FormatChar(difference.ActualChar)}'");
        builder.AppendLine($"expectedLine='{FormatLine(difference.ExpectedLine)}'");
        builder.Append($"actualLine='{FormatLine(difference.ActualLine)}'");
        return builder.ToString();
    }

    private static string FormatPath (string? expectedJsonPath)
    {
        return string.IsNullOrWhiteSpace(expectedJsonPath) ? "<inline>" : expectedJsonPath;
    }

    private static string FormatLine (string value)
    {
        StringBuilder builder = new();
        foreach (char character in value)
        {
            builder.Append(FormatChar(character));
        }

        return builder.ToString();
    }

    private static string FormatChar (char? value)
    {
        return value switch
        {
            null => "<end>",
            '\r' => "\\r",
            '\n' => "\\n",
            '\t' => "\\t",
            '\\' => "\\\\",
            '\'' => "\\'",
            '"' => "\\\"",
            char character when char.IsControl(character) => $"\\u{(int)character:X4}",
            char character => character.ToString(),
        };
    }
}
