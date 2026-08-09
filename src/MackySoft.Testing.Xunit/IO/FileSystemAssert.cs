namespace MackySoft.Testing.Xunit.IO;

/// <summary> Creates fluent xUnit assertions for filesystem paths. </summary>
public static class FileSystemAssert
{
    /// <summary> Creates an assertion that accepts either a file or a directory. </summary>
    /// <param name="path"> The path to inspect. </param>
    /// <returns> A fluent path assertion. </returns>
    public static PathAssertion ForPath (string path)
    {
        return new PathAssertion(path);
    }

    /// <summary> Creates an assertion that requires a directory when existence is checked. </summary>
    /// <param name="directoryPath"> The directory path to inspect. </param>
    /// <returns> A fluent directory assertion. </returns>
    public static DirectoryAssertion ForDirectory (string directoryPath)
    {
        return new DirectoryAssertion(directoryPath);
    }

    /// <summary> Creates an assertion that requires a file when existence is checked. </summary>
    /// <param name="filePath"> The file path to inspect. </param>
    /// <returns> A fluent file assertion. </returns>
    public static FileAssertion ForFile (string filePath)
    {
        return new FileAssertion(filePath);
    }
}
