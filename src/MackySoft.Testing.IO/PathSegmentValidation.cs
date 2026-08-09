namespace MackySoft.Testing.IO;

internal static class PathSegmentValidation
{
    private const string WindowsForbiddenFileNameCharacters = "<>:\"|?*";
    private static readonly char[] DirectorySeparators = ['/', '\\'];

    public static bool ContainsDirectorySeparator (string value)
    {
        return value.IndexOfAny(DirectorySeparators) >= 0;
    }

    public static bool IsRootedPath (string path)
    {
        return Path.IsPathRooted(path) || IsWindowsRootedPath(path);
    }

    public static bool IsPortableSingleSegment (string value)
    {
        return !string.IsNullOrWhiteSpace(value)
            && value is not "." and not ".."
            && !ContainsDirectorySeparator(value)
            && !IsWindowsRootedPath(value)
            && !ContainsWindowsForbiddenCharacter(value)
            && !EndsWithWhitespaceOrPeriod(value)
            && !IsWindowsReservedDeviceName(value);
    }

    public static string[] Split (string relativePath)
    {
        return relativePath.Split(DirectorySeparators, StringSplitOptions.None);
    }

    private static bool IsWindowsRootedPath (string path)
    {
        if (path.Length >= 1 && path[0] == '\\')
        {
            return true;
        }

        return path.Length >= 2 && char.IsAsciiLetter(path[0]) && path[1] == ':';
    }

    private static bool ContainsWindowsForbiddenCharacter (string value)
    {
        foreach (char character in value)
        {
            if (char.IsControl(character) || WindowsForbiddenFileNameCharacters.Contains(character))
            {
                return true;
            }
        }

        return false;
    }

    private static bool EndsWithWhitespaceOrPeriod (string value)
    {
        char lastCharacter = value[^1];
        return char.IsWhiteSpace(lastCharacter) || lastCharacter == '.';
    }

    private static bool IsWindowsReservedDeviceName (string value)
    {
        int extensionSeparatorIndex = value.IndexOf('.');
        ReadOnlySpan<char> baseName = extensionSeparatorIndex >= 0
            ? value.AsSpan(0, extensionSeparatorIndex)
            : value.AsSpan();

        if (baseName.Equals("CON", StringComparison.OrdinalIgnoreCase)
            || baseName.Equals("PRN", StringComparison.OrdinalIgnoreCase)
            || baseName.Equals("AUX", StringComparison.OrdinalIgnoreCase)
            || baseName.Equals("NUL", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (baseName.Length != 4 || !IsWindowsReservedDeviceDigit(baseName[3]))
        {
            return false;
        }

        ReadOnlySpan<char> devicePrefix = baseName[..3];
        return devicePrefix.Equals("COM", StringComparison.OrdinalIgnoreCase)
            || devicePrefix.Equals("LPT", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsWindowsReservedDeviceDigit (char value)
    {
        return value is (>= '1' and <= '9') or '\u00B9' or '\u00B2' or '\u00B3';
    }
}
