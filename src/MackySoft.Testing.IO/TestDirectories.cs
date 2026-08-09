namespace MackySoft.Testing.IO;

/// <summary> Creates uniquely named temporary directory scopes for tests. </summary>
public static class TestDirectories
{
    /// <summary> Creates a directory whose lifetime is owned by the returned scope. </summary>
    /// <param name="areaName"> A portable single path segment that groups related tests. </param>
    /// <param name="testCaseName"> A portable single path segment that identifies the test case. </param>
    /// <param name="cleanupMode"> The behavior used when the scope cannot delete its directory. </param>
    /// <returns> A scope rooted under the operating system temporary directory. </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when either name is not a portable path segment.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException"> Thrown when <paramref name="cleanupMode" /> is undefined. </exception>
    /// <exception cref="IOException"> Thrown when the directory cannot be created. </exception>
    /// <exception cref="UnauthorizedAccessException"> Thrown when creation is not authorized. </exception>
    public static TestDirectoryScope CreateTempScope (
        string areaName,
        string testCaseName,
        DirectoryCleanupMode cleanupMode = DirectoryCleanupMode.Strict)
    {
        ValidateSegment(areaName, nameof(areaName));
        ValidateSegment(testCaseName, nameof(testCaseName));
        ValidateCleanupMode(cleanupMode);

        string fullPath = Path.Combine(
            Path.GetTempPath(),
            areaName,
            testCaseName,
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(fullPath);
        return new TestDirectoryScope(fullPath, cleanupMode);
    }

    private static void ValidateSegment (string segment, string parameterName)
    {
        if (!PathSegmentValidation.IsPortableSingleSegment(segment))
        {
            throw new ArgumentException(
                "Name must be a portable path segment on every supported operating system.",
                parameterName);
        }
    }

    private static void ValidateCleanupMode (DirectoryCleanupMode cleanupMode)
    {
        if (cleanupMode is not DirectoryCleanupMode.Strict and not DirectoryCleanupMode.BestEffort)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cleanupMode),
                cleanupMode,
                "Cleanup mode must be a defined value.");
        }
    }
}
