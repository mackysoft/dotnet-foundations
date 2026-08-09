namespace MackySoft.Testing.Xunit.Json;

internal sealed record TextDifference (
    int FirstDifferenceIndex,
    int Line,
    int Column,
    char? ExpectedChar,
    char? ActualChar,
    string ExpectedLine,
    string ActualLine)
{
    public static TextDifference Between (string expected, string actual)
    {
        int index = FindFirstDifferenceIndex(expected, actual);
        (int line, int column) = ResolveLocation(index < expected.Length ? expected : actual, index);

        return new TextDifference(
            index,
            line,
            column,
            index < expected.Length ? expected[index] : null,
            index < actual.Length ? actual[index] : null,
            ExtractLine(expected, index),
            ExtractLine(actual, index));
    }

    private static int FindFirstDifferenceIndex (string expected, string actual)
    {
        int length = Math.Min(expected.Length, actual.Length);
        for (int index = 0; index < length; index++)
        {
            if (expected[index] != actual[index])
            {
                return index;
            }
        }

        return length;
    }

    private static (int Line, int Column) ResolveLocation (string text, int index)
    {
        int line = 1;
        int column = 1;
        int limit = Math.Min(index, text.Length);

        for (int textIndex = 0; textIndex < limit; textIndex++)
        {
            if (text[textIndex] == '\r')
            {
                if (textIndex + 1 < limit && text[textIndex + 1] == '\n')
                {
                    textIndex++;
                }

                line++;
                column = 1;
            }
            else if (text[textIndex] == '\n')
            {
                line++;
                column = 1;
            }
            else
            {
                column++;
            }
        }

        return (line, column);
    }

    private static string ExtractLine (string text, int index)
    {
        if (text.Length == 0)
        {
            return string.Empty;
        }

        int safeIndex = Math.Clamp(index, 0, text.Length - 1);
        int start = safeIndex;
        while (start > 0 && text[start - 1] is not '\r' and not '\n')
        {
            start--;
        }

        int end = safeIndex;
        while (end < text.Length && text[end] is not '\r' and not '\n')
        {
            end++;
        }

        return text[start..end];
    }
}
