namespace MackySoft.Testing.IO;

internal static class TestDirectoryCleanup
{
    private const int DeleteAttemptCount = 10;
    private static readonly TimeSpan DeleteRetryDelay = TimeSpan.FromMilliseconds(25);

    public static void DeleteRecursively (string directoryPath)
    {
        ClearReadOnlyFileAttributes(directoryPath);

        Exception? lastException = null;
        for (int attempt = 0; attempt < DeleteAttemptCount; attempt++)
        {
            if (!Directory.Exists(directoryPath))
            {
                return;
            }

            try
            {
                Directory.Delete(directoryPath, recursive: true);
                return;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                lastException = exception;
                if (attempt < DeleteAttemptCount - 1)
                {
                    Thread.Sleep(DeleteRetryDelay);
                }
            }
        }

        throw lastException ?? new IOException($"Directory was not deleted: {directoryPath}");
    }

    private static void ClearReadOnlyFileAttributes (string directoryPath)
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        EnumerationOptions options = new()
        {
            AttributesToSkip = FileAttributes.ReparsePoint,
            RecurseSubdirectories = true,
        };

        foreach (string filePath in Directory.EnumerateFiles(directoryPath, "*", options))
        {
            FileAttributes attributes = File.GetAttributes(filePath);
            if ((attributes & FileAttributes.ReadOnly) != 0)
            {
                File.SetAttributes(filePath, attributes & ~FileAttributes.ReadOnly);
            }
        }
    }
}
