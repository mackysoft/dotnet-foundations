using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.IO;

internal sealed class PathAssertionCore
{
    public PathAssertionCore (string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new XunitException("Path must not be null or whitespace.");
        }

        ActualPath = path;
    }

    public static StringComparer PathNameComparer =>
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    private static StringComparison PathNameComparison =>
        OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    public string ActualPath { get; }

    public void AssertExists (FileSystemEntryKind expectedKind)
    {
        if (!FileSystemEntryInspector.TryGetEntryKind(ActualPath, out FileSystemEntryKind actualKind))
        {
            throw new XunitException(
                $"{DescribeEntryKind(expectedKind)} '{ActualPath}' expected to exist, but it does not exist.");
        }

        if (expectedKind != FileSystemEntryKind.Path && expectedKind != actualKind)
        {
            throw new XunitException(
                $"{DescribeEntryKind(expectedKind)} '{ActualPath}' expected to exist, but {DescribeActualEntryKind(actualKind)} exists.");
        }
    }

    public void AssertDoesNotExist ()
    {
        if (FileSystemEntryInspector.TryGetEntryKind(ActualPath, out FileSystemEntryKind actualKind))
        {
            throw new XunitException(
                $"Path '{ActualPath}' expected to not exist, but {DescribeActualEntryKind(actualKind)} exists.");
        }
    }

    public void AssertRooted ()
    {
        if (!Path.IsPathRooted(ActualPath))
        {
            throw new XunitException($"Path '{ActualPath}' expected to be rooted, but it was relative.");
        }
    }

    public void AssertEqualsNormalized (string expectedPath)
    {
        string normalizedExpected = NormalizePath(expectedPath);
        string normalizedActual = NormalizePath(ActualPath);
        if (!string.Equals(normalizedActual, normalizedExpected, PathNameComparison))
        {
            throw new XunitException(
                $"Path '{ActualPath}' expected normalized path '{normalizedExpected}', but was '{normalizedActual}'.");
        }
    }

    public void AssertUnderDirectory (string expectedParentDirectory)
    {
        string normalizedParent = NormalizePath(expectedParentDirectory);
        string normalizedActual = NormalizePath(ActualPath);
        if (!IsSameOrUnderPath(normalizedActual, normalizedParent))
        {
            throw new XunitException(
                $"Path '{normalizedActual}' expected to be under '{normalizedParent}', but it was outside.");
        }
    }

    public void AssertFileName (string expectedFileName)
    {
        if (string.IsNullOrWhiteSpace(expectedFileName))
        {
            throw new XunitException("Expected file name must not be null or whitespace.");
        }

        string actualFileName = Path.GetFileName(ActualPath);
        if (!string.Equals(actualFileName, expectedFileName, PathNameComparison))
        {
            throw new XunitException(
                $"Path '{ActualPath}' expected file name '{expectedFileName}', but was '{actualFileName}'.");
        }
    }

    private static bool PathExists (string path)
    {
        return File.Exists(path) || Directory.Exists(path);
    }

    private static bool IsSameOrUnderPath (string path, string parentPath)
    {
        if (string.Equals(path, parentPath, PathNameComparison))
        {
            return true;
        }

        string parentPrefix = Path.EndsInDirectorySeparator(parentPath)
            ? parentPath
            : parentPath + Path.DirectorySeparatorChar;
        return path.StartsWith(parentPrefix, PathNameComparison);
    }

    private static string NormalizePath (string inputPath)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
        {
            throw new XunitException("Path must not be null or whitespace.");
        }

        string fullPath = Path.GetFullPath(inputPath);
        string resolvedPath = ResolveSymbolicLinks(fullPath);
        string aliasNormalizedPath = NormalizeMacOSPrivateAlias(resolvedPath);
        return TrimTrailingDirectorySeparators(aliasNormalizedPath);
    }

    private static string TrimTrailingDirectorySeparators (string fullPath)
    {
        string? root = Path.GetPathRoot(fullPath);
        if (!string.IsNullOrEmpty(root) && string.Equals(fullPath, root, PathNameComparison))
        {
            return fullPath;
        }

        return fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }

    private static string ResolveSymbolicLinks (string fullPath)
    {
        string? root = Path.GetPathRoot(fullPath);
        if (string.IsNullOrEmpty(root))
        {
            return fullPath;
        }

        string relativePath = fullPath[root.Length..];
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return root;
        }

        string[] pathSegments = relativePath.Split(
            [Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar],
            StringSplitOptions.RemoveEmptyEntries);
        string currentPath = root;

        for (int index = 0; index < pathSegments.Length; index++)
        {
            string candidatePath = Path.Combine(currentPath, pathSegments[index]);
            if (PathExists(candidatePath))
            {
                currentPath = ResolveSymbolicLinkTarget(candidatePath);
                continue;
            }

            currentPath = candidatePath;
            for (int remainingIndex = index + 1; remainingIndex < pathSegments.Length; remainingIndex++)
            {
                currentPath = Path.Combine(currentPath, pathSegments[remainingIndex]);
            }

            break;
        }

        return currentPath;
    }

    private static string ResolveSymbolicLinkTarget (string path)
    {
        FileSystemInfo fileSystemInfo;
        if (Directory.Exists(path))
        {
            fileSystemInfo = new DirectoryInfo(path);
        }
        else if (File.Exists(path))
        {
            fileSystemInfo = new FileInfo(path);
        }
        else
        {
            return path;
        }

        if (string.IsNullOrEmpty(fileSystemInfo.LinkTarget))
        {
            return path;
        }

        try
        {
            FileSystemInfo? finalTarget = fileSystemInfo.ResolveLinkTarget(returnFinalTarget: true);
            return finalTarget is null
                ? path
                : Path.GetFullPath(finalTarget.FullName);
        }
        catch (IOException)
        {
            return path;
        }
        catch (UnauthorizedAccessException)
        {
            return path;
        }
    }

    private static string NormalizeMacOSPrivateAlias (string path)
    {
        if (!OperatingSystem.IsMacOS())
        {
            return path;
        }

        const string UnixPrivatePrefix = "/private/";
        if (!path.StartsWith(UnixPrivatePrefix, StringComparison.Ordinal))
        {
            return path;
        }

        string pathWithoutPrivatePrefix = path[(UnixPrivatePrefix.Length - 1)..];
        return PathExists(pathWithoutPrivatePrefix)
            ? pathWithoutPrivatePrefix
            : path;
    }

    private static string DescribeEntryKind (FileSystemEntryKind kind)
    {
        return kind switch
        {
            FileSystemEntryKind.Path => "Path",
            FileSystemEntryKind.File => "File",
            FileSystemEntryKind.Directory => "Directory",
            FileSystemEntryKind.SymbolicLink => "Symbolic link",
            _ => "Path",
        };
    }

    private static string DescribeActualEntryKind (FileSystemEntryKind kind)
    {
        return kind switch
        {
            FileSystemEntryKind.File => "a file",
            FileSystemEntryKind.Directory => "a directory",
            FileSystemEntryKind.SymbolicLink => "a symbolic link",
            _ => "a filesystem entry",
        };
    }
}
