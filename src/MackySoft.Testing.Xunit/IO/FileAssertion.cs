using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.IO;

/// <summary> Provides fluent assertions for a file path. </summary>
public sealed class FileAssertion
{
    private readonly PathAssertionCore core;

    internal FileAssertion (string path)
    {
        core = new PathAssertionCore(path);
    }

    /// <summary> Asserts that a file exists at the path. </summary>
    /// <returns> This assertion. </returns>
    public FileAssertion Exists ()
    {
        core.AssertExists(FileSystemEntryKind.File);
        return this;
    }

    /// <summary> Asserts that no filesystem entry exists at the path. </summary>
    /// <returns> This assertion. </returns>
    public FileAssertion DoesNotExist ()
    {
        core.AssertDoesNotExist();
        return this;
    }

    /// <summary> Asserts that the path is rooted on the current operating system. </summary>
    /// <returns> This assertion. </returns>
    public FileAssertion IsRooted ()
    {
        core.AssertRooted();
        return this;
    }

    /// <summary> Asserts equality after absolute-path, symbolic-link, and macOS alias normalization. </summary>
    /// <param name="expectedPath"> The expected path. </param>
    /// <returns> This assertion. </returns>
    public FileAssertion EqualsNormalized (string expectedPath)
    {
        core.AssertEqualsNormalized(expectedPath);
        return this;
    }

    /// <summary> Asserts that the normalized path is equal to or beneath an expected directory. </summary>
    /// <param name="expectedParentDirectory"> The expected directory boundary. </param>
    /// <returns> This assertion. </returns>
    public FileAssertion IsUnderDirectory (string expectedParentDirectory)
    {
        core.AssertUnderDirectory(expectedParentDirectory);
        return this;
    }

    /// <summary> Asserts that the final path segment equals an expected file name. </summary>
    /// <param name="expectedFileName"> The expected final segment. </param>
    /// <returns> This assertion. </returns>
    public FileAssertion HasFileName (string expectedFileName)
    {
        core.AssertFileName(expectedFileName);
        return this;
    }

    /// <summary> Asserts the file-name extension using platform path-name comparison. </summary>
    /// <param name="expectedExtension"> The expected extension, with or without a leading period. </param>
    /// <returns> This assertion. </returns>
    public FileAssertion HasExtension (string expectedExtension)
    {
        if (string.IsNullOrWhiteSpace(expectedExtension))
        {
            throw new XunitException("File extension must not be null or whitespace.");
        }

        string normalizedExpected = expectedExtension.StartsWith(".", StringComparison.Ordinal)
            ? expectedExtension
            : $".{expectedExtension}";
        string actualExtension = Path.GetExtension(core.ActualPath);
        if (!PathAssertionCore.PathNameComparer.Equals(actualExtension, normalizedExpected))
        {
            throw new XunitException(
                $"Path '{core.ActualPath}' expected extension '{normalizedExpected}', but was '{actualExtension}'.");
        }

        return this;
    }
}
