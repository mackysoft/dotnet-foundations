using System.Text;

namespace MackySoft.Testing.IO;

/// <summary> Owns a temporary test directory and resolves paths beneath it. </summary>
/// <remarks>
/// A scope returned by <see cref="GetDirectory" /> shares the root scope lifetime and does not delete independently.
/// Relative paths are checked lexically and may intentionally traverse a symbolic link created beneath the scope.
/// </remarks>
public sealed class TestDirectoryScope : IDisposable
{
    private static readonly UTF8Encoding Utf8WithoutByteOrderMark = new(
        encoderShouldEmitUTF8Identifier: false,
        throwOnInvalidBytes: true);

    private readonly DirectoryCleanupMode cleanupMode;
    private readonly string normalizedRootPath;
    private readonly TestDirectoryScope lifetimeOwner;
    private readonly bool ownsLifetime;

    private bool preserve;
    private bool disposed;

    internal TestDirectoryScope (string fullPath, DirectoryCleanupMode cleanupMode)
        : this(fullPath, cleanupMode, lifetimeOwner: null, ownsLifetime: true)
    {
    }

    private TestDirectoryScope (
        string fullPath,
        DirectoryCleanupMode cleanupMode,
        TestDirectoryScope? lifetimeOwner,
        bool ownsLifetime)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullPath);

        FullPath = Path.GetFullPath(fullPath);
        normalizedRootPath = EnsureTrailingDirectorySeparator(FullPath);
        this.cleanupMode = cleanupMode;
        this.ownsLifetime = ownsLifetime;
        this.lifetimeOwner = lifetimeOwner ?? this;
    }

    /// <summary> Gets the absolute path represented by this scope. </summary>
    public string FullPath { get; }

    /// <summary> Creates a non-owning scope for a relative directory path. </summary>
    /// <param name="relativePath"> A non-empty relative path composed of portable segments. </param>
    /// <returns> A scope that shares this scope's root lifetime. </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the path is not a non-empty relative path composed only of portable segments.
    /// </exception>
    /// <exception cref="ObjectDisposedException"> Thrown when this scope or the root lifetime has ended. </exception>
    public TestDirectoryScope GetDirectory (string relativePath)
    {
        string fullPath = GetPath(relativePath);
        return new TestDirectoryScope(
            fullPath,
            cleanupMode,
            lifetimeOwner,
            ownsLifetime: false);
    }

    /// <summary> Resolves a relative path without creating a filesystem entry. </summary>
    /// <param name="relativePath"> A non-empty relative path composed of portable segments. </param>
    /// <returns> The absolute path beneath this scope. </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the path is not a non-empty relative path composed only of portable segments.
    /// </exception>
    /// <exception cref="ObjectDisposedException"> Thrown when this scope or the root lifetime has ended. </exception>
    public string GetPath (string relativePath)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);

        if (PathSegmentValidation.IsRootedPath(relativePath))
        {
            throw new ArgumentException("Path must be relative.", nameof(relativePath));
        }

        string[] pathSegments = PathSegmentValidation.Split(relativePath);
        ValidateRelativePathSegments(pathSegments, nameof(relativePath));

        string fullPath = Path.GetFullPath(Path.Combine(BuildPathParts(pathSegments)));
        if (!fullPath.StartsWith(normalizedRootPath, StringComparison.Ordinal))
        {
            throw new ArgumentException("Path must remain under the scope root.", nameof(relativePath));
        }

        return fullPath;
    }

    /// <summary> Creates a directory beneath this scope. </summary>
    /// <param name="relativePath"> A non-empty relative path composed of portable segments. </param>
    /// <returns> The absolute path of the created directory. </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the path is not a non-empty relative path composed only of portable segments.
    /// </exception>
    /// <exception cref="ObjectDisposedException"> Thrown when this scope or the root lifetime has ended. </exception>
    public string CreateDirectory (string relativePath)
    {
        string fullPath = GetPath(relativePath);
        Directory.CreateDirectory(fullPath);
        return fullPath;
    }

    /// <summary> Writes UTF-8 text without a byte-order mark beneath this scope. </summary>
    /// <param name="relativePath"> A non-empty relative file path composed of portable segments. </param>
    /// <param name="contents"> The complete file contents. </param>
    /// <returns> The absolute path of the written file. </returns>
    /// <exception cref="ArgumentNullException"> Thrown when <paramref name="contents" /> is <see langword="null" />. </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the path is not a non-empty relative path composed only of portable segments.
    /// </exception>
    /// <exception cref="ObjectDisposedException"> Thrown when this scope or the root lifetime has ended. </exception>
    public string WriteFile (string relativePath, string contents)
    {
        ArgumentNullException.ThrowIfNull(contents);

        string fullPath = GetWritableFilePath(relativePath);
        File.WriteAllText(fullPath, contents, Utf8WithoutByteOrderMark);
        return fullPath;
    }

    /// <summary> Asynchronously writes UTF-8 text without a byte-order mark beneath this scope. </summary>
    /// <param name="relativePath"> A non-empty relative file path composed of portable segments. </param>
    /// <param name="contents"> The complete file contents. </param>
    /// <param name="cancellationToken"> The token that cancels the write operation. </param>
    /// <returns> The absolute path of the written file. </returns>
    /// <exception cref="ArgumentNullException"> Thrown when <paramref name="contents" /> is <see langword="null" />. </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the path is not a non-empty relative path composed only of portable segments.
    /// </exception>
    /// <exception cref="ObjectDisposedException"> Thrown when this scope or the root lifetime has ended. </exception>
    /// <exception cref="OperationCanceledException"> Thrown when <paramref name="cancellationToken" /> is canceled. </exception>
    public async Task<string> WriteFileAsync (
        string relativePath,
        string contents,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(contents);
        cancellationToken.ThrowIfCancellationRequested();

        string fullPath = GetWritableFilePath(relativePath);
        await File.WriteAllTextAsync(
            fullPath,
            contents,
            Utf8WithoutByteOrderMark,
            cancellationToken).ConfigureAwait(false);
        return fullPath;
    }

    /// <summary> Writes bytes beneath this scope. </summary>
    /// <param name="relativePath"> A non-empty relative file path composed of portable segments. </param>
    /// <param name="bytes"> The complete file contents. </param>
    /// <returns> The absolute path of the written file. </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the path is not a non-empty relative path composed only of portable segments.
    /// </exception>
    /// <exception cref="ObjectDisposedException"> Thrown when this scope or the root lifetime has ended. </exception>
    public string WriteBytes (string relativePath, ReadOnlySpan<byte> bytes)
    {
        string fullPath = GetWritableFilePath(relativePath);
        using FileStream stream = new(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        stream.Write(bytes);
        return fullPath;
    }

    /// <summary> Prevents deletion of the root directory when its owning scope is disposed. </summary>
    /// <exception cref="ObjectDisposedException"> Thrown when this scope or the root lifetime has ended. </exception>
    public void Preserve ()
    {
        ThrowIfDisposed();
        lifetimeOwner.preserve = true;
    }

    /// <inheritdoc />
    public void Dispose ()
    {
        if (disposed)
        {
            return;
        }

        if (!ownsLifetime)
        {
            disposed = true;
            return;
        }

        if (preserve || !Directory.Exists(FullPath))
        {
            disposed = true;
            return;
        }

        try
        {
            TestDirectoryCleanup.DeleteRecursively(FullPath);
            disposed = true;
        }
        catch (Exception exception) when (
            cleanupMode == DirectoryCleanupMode.BestEffort
            && exception is IOException or UnauthorizedAccessException)
        {
            disposed = true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new IOException($"Failed to delete directory '{FullPath}'.", exception);
        }
    }

    private string[] BuildPathParts (string[] pathSegments)
    {
        string[] pathParts = new string[pathSegments.Length + 1];
        pathParts[0] = FullPath;
        pathSegments.CopyTo(pathParts, 1);
        return pathParts;
    }

    private string GetWritableFilePath (string relativePath)
    {
        string fullPath = GetPath(relativePath);
        string? directoryPath = Path.GetDirectoryName(fullPath);
        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            throw new InvalidOperationException($"Directory path could not be determined: {fullPath}");
        }

        Directory.CreateDirectory(directoryPath);
        return fullPath;
    }

    private void ThrowIfDisposed ()
    {
        if (disposed || lifetimeOwner.disposed)
        {
            throw new ObjectDisposedException(nameof(TestDirectoryScope));
        }
    }

    private static void ValidateRelativePathSegments (string[] pathSegments, string parameterName)
    {
        foreach (string segment in pathSegments)
        {
            if (!PathSegmentValidation.IsPortableSingleSegment(segment))
            {
                throw new ArgumentException(
                    "Path must contain only segments that are portable on every supported operating system.",
                    parameterName);
            }
        }
    }

    private static string EnsureTrailingDirectorySeparator (string path)
    {
        return Path.EndsInDirectorySeparator(path)
            ? path
            : path + Path.DirectorySeparatorChar;
    }
}
