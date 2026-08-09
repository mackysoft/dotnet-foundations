using MackySoft.Testing.IO;
using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.IO;

/// <summary> Provides fluent assertions for a directory and its immediate entries. </summary>
public sealed class DirectoryAssertion
{
    private readonly PathAssertionCore core;
    private readonly Dictionary<string, FileSystemEntryKind> expectedEntries;

    internal DirectoryAssertion (string path)
    {
        core = new PathAssertionCore(path);
        expectedEntries = new Dictionary<string, FileSystemEntryKind>(PathAssertionCore.PathNameComparer);
    }

    /// <summary> Asserts that a directory exists at the path. </summary>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion Exists ()
    {
        core.AssertExists(FileSystemEntryKind.Directory);
        return this;
    }

    /// <summary> Asserts that no filesystem entry exists at the path. </summary>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion DoesNotExist ()
    {
        core.AssertDoesNotExist();
        return this;
    }

    /// <summary> Asserts that the path is rooted on the current operating system. </summary>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion IsRooted ()
    {
        core.AssertRooted();
        return this;
    }

    /// <summary> Asserts equality after absolute-path, symbolic-link, and macOS alias normalization. </summary>
    /// <param name="expectedPath"> The expected path. </param>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion EqualsNormalized (string expectedPath)
    {
        core.AssertEqualsNormalized(expectedPath);
        return this;
    }

    /// <summary> Asserts that the normalized path is equal to or beneath an expected directory. </summary>
    /// <param name="expectedParentDirectory"> The expected directory boundary. </param>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion IsUnderDirectory (string expectedParentDirectory)
    {
        core.AssertUnderDirectory(expectedParentDirectory);
        return this;
    }

    /// <summary> Asserts that the final path segment equals an expected file name. </summary>
    /// <param name="expectedFileName"> The expected final segment. </param>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion HasFileName (string expectedFileName)
    {
        core.AssertFileName(expectedFileName);
        return this;
    }

    /// <summary> Asserts that an immediate child directory exists and records it for exact matching. </summary>
    /// <param name="childName"> A portable single path segment. </param>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion HasDirectory (string childName)
    {
        EnsureDirectoryExists();
        string childPath = ResolveChildPath(childName);
        if (!Directory.Exists(childPath))
        {
            throw new XunitException(
                $"Directory '{core.ActualPath}' expected child directory '{childName}', but it was not found.");
        }

        AddExpectedEntry(childName, FileSystemEntryKind.Directory);
        return this;
    }

    /// <summary> Asserts and inspects an immediate child directory. </summary>
    /// <param name="childName"> A portable single path segment. </param>
    /// <param name="assertion"> The assertions to apply to the child directory. </param>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion HasDirectory (string childName, Action<DirectoryAssertion> assertion)
    {
        ArgumentNullException.ThrowIfNull(assertion);

        HasDirectory(childName);
        assertion(new DirectoryAssertion(ResolveChildPath(childName)));
        return this;
    }

    /// <summary> Asserts that an immediate child file exists and records it for exact matching. </summary>
    /// <param name="childName"> A portable single path segment. </param>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion HasFile (string childName)
    {
        EnsureDirectoryExists();
        string childPath = ResolveChildPath(childName);
        if (!File.Exists(childPath))
        {
            throw new XunitException(
                $"Directory '{core.ActualPath}' expected child file '{childName}', but it was not found.");
        }

        AddExpectedEntry(childName, FileSystemEntryKind.File);
        return this;
    }

    /// <summary> Asserts and inspects an immediate child file. </summary>
    /// <param name="childName"> A portable single path segment. </param>
    /// <param name="assertion"> The assertions to apply to the child file. </param>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion HasFile (string childName, Action<FileAssertion> assertion)
    {
        ArgumentNullException.ThrowIfNull(assertion);

        HasFile(childName);
        assertion(new FileAssertion(ResolveChildPath(childName)));
        return this;
    }

    /// <summary> Asserts that the directory contains exactly the child entries recorded by this assertion. </summary>
    /// <returns> This assertion. </returns>
    public DirectoryAssertion MatchesExactly ()
    {
        EnsureDirectoryExists();

        Dictionary<string, FileSystemEntryKind> actualEntries = new(PathAssertionCore.PathNameComparer);
        foreach (string entryPath in Directory.EnumerateFileSystemEntries(core.ActualPath))
        {
            string entryName = Path.GetFileName(entryPath);
            FileSystemEntryKind actualKind = ResolveEntryKind(entryPath);
            if (!expectedEntries.TryGetValue(entryName, out FileSystemEntryKind expectedKind))
            {
                throw new XunitException(
                    $"Directory '{core.ActualPath}' contains unexpected {DescribeEntryKind(actualKind)} '{entryName}'.");
            }

            if (expectedKind != actualKind)
            {
                throw new XunitException(
                    $"Directory '{core.ActualPath}' expected '{entryName}' to be a {DescribeEntryKind(expectedKind)}, but it was {DescribeEntryKind(actualKind)}.");
            }

            actualEntries[entryName] = actualKind;
        }

        foreach ((string entryName, FileSystemEntryKind expectedKind) in expectedEntries)
        {
            if (!actualEntries.ContainsKey(entryName))
            {
                throw new XunitException(
                    $"Directory '{core.ActualPath}' expected {DescribeEntryKind(expectedKind)} '{entryName}', but it was not found.");
            }
        }

        return this;
    }

    private void EnsureDirectoryExists ()
    {
        core.AssertExists(FileSystemEntryKind.Directory);
    }

    private string ResolveChildPath (string childName)
    {
        if (!PathSegmentValidation.IsPortableSingleSegment(childName))
        {
            throw new XunitException(
                $"Child entry name '{childName}' must be a non-empty portable single path segment.");
        }

        return Path.Combine(core.ActualPath, childName);
    }

    private void AddExpectedEntry (string childName, FileSystemEntryKind expectedKind)
    {
        if (expectedEntries.TryGetValue(childName, out FileSystemEntryKind existingKind) && existingKind != expectedKind)
        {
            throw new XunitException(
                $"Directory '{core.ActualPath}' has conflicting expectations for '{childName}': expected {DescribeEntryKind(existingKind)} and {DescribeEntryKind(expectedKind)}.");
        }

        expectedEntries[childName] = expectedKind;
    }

    private static FileSystemEntryKind ResolveEntryKind (string path)
    {
        if (FileSystemEntryInspector.TryGetEntryKind(path, out FileSystemEntryKind entryKind))
        {
            return entryKind;
        }

        throw new XunitException($"Directory entry '{path}' disappeared while it was being inspected.");
    }

    private static string DescribeEntryKind (FileSystemEntryKind kind)
    {
        return kind switch
        {
            FileSystemEntryKind.File => "file",
            FileSystemEntryKind.Directory => "directory",
            FileSystemEntryKind.SymbolicLink => "symbolic link",
            _ => "path",
        };
    }
}
