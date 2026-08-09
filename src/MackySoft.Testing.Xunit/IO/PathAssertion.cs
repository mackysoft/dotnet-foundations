namespace MackySoft.Testing.Xunit.IO;

/// <summary> Provides fluent assertions for a filesystem path of either entry kind. </summary>
public sealed class PathAssertion
{
    private readonly PathAssertionCore core;

    internal PathAssertion (string path)
    {
        core = new PathAssertionCore(path);
    }

    /// <summary> Asserts that a filesystem entry exists at the path. </summary>
    /// <returns> This assertion. </returns>
    public PathAssertion Exists ()
    {
        core.AssertExists(FileSystemEntryKind.Path);
        return this;
    }

    /// <summary> Asserts that no filesystem entry exists at the path. </summary>
    /// <returns> This assertion. </returns>
    public PathAssertion DoesNotExist ()
    {
        core.AssertDoesNotExist();
        return this;
    }

    /// <summary> Asserts that the path is rooted on the current operating system. </summary>
    /// <returns> This assertion. </returns>
    public PathAssertion IsRooted ()
    {
        core.AssertRooted();
        return this;
    }

    /// <summary> Asserts equality after absolute-path, symbolic-link, and macOS alias normalization. </summary>
    /// <param name="expectedPath"> The expected path. </param>
    /// <returns> This assertion. </returns>
    public PathAssertion EqualsNormalized (string expectedPath)
    {
        core.AssertEqualsNormalized(expectedPath);
        return this;
    }

    /// <summary> Asserts that the normalized path is equal to or beneath an expected directory. </summary>
    /// <param name="expectedParentDirectory"> The expected directory boundary. </param>
    /// <returns> This assertion. </returns>
    public PathAssertion IsUnderDirectory (string expectedParentDirectory)
    {
        core.AssertUnderDirectory(expectedParentDirectory);
        return this;
    }

    /// <summary> Asserts that the final path segment equals an expected file name. </summary>
    /// <param name="expectedFileName"> The expected final segment. </param>
    /// <returns> This assertion. </returns>
    public PathAssertion HasFileName (string expectedFileName)
    {
        core.AssertFileName(expectedFileName);
        return this;
    }
}
