namespace MackySoft.Testing.Xunit.IO;

internal static class FileSystemEntryInspector
{
    public static bool TryGetEntryKind (string path, out FileSystemEntryKind entryKind)
    {
        if (TryGetSymbolicLinkKind(path, out entryKind))
        {
            return true;
        }

        if (Directory.Exists(path))
        {
            entryKind = FileSystemEntryKind.Directory;
            return true;
        }

        if (File.Exists(path))
        {
            entryKind = FileSystemEntryKind.File;
            return true;
        }

        string fullPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        string? parentDirectoryPath = Path.GetDirectoryName(fullPath);
        if (string.IsNullOrEmpty(parentDirectoryPath))
        {
            return TryGetRootEntryKind(fullPath, out entryKind);
        }

        string entryName = Path.GetFileName(fullPath);
        try
        {
            foreach (FileSystemInfo entry in new DirectoryInfo(parentDirectoryPath).EnumerateFileSystemInfos())
            {
                if (!PathAssertionCore.PathNameComparer.Equals(entry.Name, entryName))
                {
                    continue;
                }

                entryKind = ResolveUnavailableTargetKind(entry);
                return true;
            }
        }
        catch (DirectoryNotFoundException)
        {
            entryKind = FileSystemEntryKind.Path;
            return false;
        }

        entryKind = FileSystemEntryKind.Path;
        return false;
    }

    private static bool TryGetSymbolicLinkKind (string path, out FileSystemEntryKind entryKind)
    {
        FileInfo link = new(path);
        if (string.IsNullOrEmpty(link.LinkTarget))
        {
            entryKind = FileSystemEntryKind.Path;
            return false;
        }

        FileSystemInfo? finalTarget = link.ResolveLinkTarget(returnFinalTarget: true);
        if (finalTarget is not null && Directory.Exists(finalTarget.FullName))
        {
            entryKind = FileSystemEntryKind.Directory;
            return true;
        }

        if (finalTarget is not null && File.Exists(finalTarget.FullName))
        {
            entryKind = FileSystemEntryKind.File;
            return true;
        }

        entryKind = FileSystemEntryKind.SymbolicLink;
        return true;
    }

    private static bool TryGetRootEntryKind (string path, out FileSystemEntryKind entryKind)
    {
        try
        {
            FileAttributes attributes = File.GetAttributes(path);
            entryKind = (attributes & FileAttributes.Directory) != 0
                ? FileSystemEntryKind.Directory
                : FileSystemEntryKind.File;
            return true;
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            entryKind = FileSystemEntryKind.Path;
            return false;
        }
    }

    private static FileSystemEntryKind ResolveUnavailableTargetKind (FileSystemInfo entry)
    {
        FileAttributes attributes = entry.Attributes;
        FileInfo refreshedEntry = new(entry.FullName);
        if (!string.IsNullOrEmpty(refreshedEntry.LinkTarget)
            || (attributes & FileAttributes.ReparsePoint) != 0)
        {
            return FileSystemEntryKind.SymbolicLink;
        }

        return (attributes & FileAttributes.Directory) != 0
            ? FileSystemEntryKind.Directory
            : FileSystemEntryKind.File;
    }
}
