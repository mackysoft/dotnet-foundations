using System.Text;

namespace MackySoft.Testing.IO.Tests;

public sealed class TestDirectoryScopeTests
{
    [Fact]
    [Trait("Size", "Medium")]
    public void CreateTempScope_CreatesUniqueDirectoryUnderNamedTempPath ()
    {
        using TestDirectoryScope first = TestDirectories.CreateTempScope("testing-io", "unique-directory");
        using TestDirectoryScope second = TestDirectories.CreateTempScope("testing-io", "unique-directory");

        string expectedParent = Path.Combine(Path.GetTempPath(), "testing-io", "unique-directory");
        Assert.StartsWith(Path.GetFullPath(expectedParent), first.FullPath, StringComparison.Ordinal);
        Assert.NotEqual(first.FullPath, second.FullPath);
        Assert.True(Directory.Exists(first.FullPath));
        Assert.True(Directory.Exists(second.FullPath));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData("nested/name")]
    [InlineData("nested\\name")]
    [InlineData("C:")]
    [InlineData("name<")]
    [InlineData("name>")]
    [InlineData("name:part")]
    [InlineData("name\"part")]
    [InlineData("name|part")]
    [InlineData("name?part")]
    [InlineData("name*part")]
    [InlineData("name\u001Fpart")]
    [InlineData("name ")]
    [InlineData("name.")]
    [InlineData("CON")]
    [InlineData("con.json")]
    [InlineData("AUX.log")]
    [InlineData("COM1.txt")]
    [InlineData("LPT9.txt")]
    [InlineData("COM\u00B9.txt")]
    [Trait("Size", "Small")]
    public void CreateTempScope_Throws_WhenNameIsNotAPortableSegment (string invalidName)
    {
        Assert.Throws<ArgumentException>(
            () => TestDirectories.CreateTempScope(invalidName, "case"));
        Assert.Throws<ArgumentException>(
            () => TestDirectories.CreateTempScope("area", invalidName));
    }

    [Theory]
    [InlineData("café")]
    [InlineData("設定")]
    [InlineData("δοκιμή")]
    [InlineData("資料-😀")]
    [Trait("Size", "Medium")]
    public void CreateTempScope_AcceptsPortableUnicodeName (string portableName)
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-io", portableName);

        Assert.True(Directory.Exists(scope.FullPath));
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void CreateTempScope_ThrowsBeforeCreatingDirectory_WhenCleanupModeIsUndefined ()
    {
        string areaName = $"testing-io-invalid-mode-{Guid.NewGuid():N}";
        string areaPath = Path.Combine(Path.GetTempPath(), areaName);

        try
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => TestDirectories.CreateTempScope(
                    areaName,
                    "undefined",
                    (DirectoryCleanupMode)int.MaxValue));
            Assert.False(Directory.Exists(areaPath));
        }
        finally
        {
            if (Directory.Exists(areaPath))
            {
                Directory.Delete(areaPath, recursive: true);
            }
        }
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void GetPath_ResolvesBothPortableDirectorySeparators ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-io", "portable-separators");

        string slashPath = scope.GetPath("nested/file.txt");
        string backslashPath = scope.GetPath("nested\\file.txt");

        string expected = Path.Combine(scope.FullPath, "nested", "file.txt");
        Assert.Equal(expected, slashPath);
        Assert.Equal(expected, backslashPath);
    }

    [Theory]
    [InlineData("../outside.txt")]
    [InlineData("nested//file.txt")]
    [InlineData("nested\\\\file.txt")]
    [InlineData("nested/ /file.txt")]
    [InlineData("nested\\..\\outside.txt")]
    [InlineData("C:\\outside.txt")]
    [InlineData("nested/name*part")]
    [InlineData("nested/CON.txt")]
    [InlineData("nested/name.")]
    [InlineData("nested/name\u001Fpart")]
    [Trait("Size", "Medium")]
    public void GetPath_Throws_WhenRelativePathCanEscapeOrIsAmbiguous (string relativePath)
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-io", "invalid-relative-path");

        Assert.Throws<ArgumentException>(() => scope.GetPath(relativePath));
    }

    [Fact]
    [Trait("Size", "Medium")]
    public async Task WriteOperations_CreateParentsAndPreserveContent ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-io", "write-content");

        string textPath = scope.WriteFile("sync/text.txt", "sync");
        string bytesPath = scope.WriteBytes("bytes/value.bin", [0x01, 0x02, 0x03]);
        string asyncPath = await scope.WriteFileAsync("async/text.txt", "async", CancellationToken.None);

        Assert.Equal("sync", File.ReadAllText(textPath, new UTF8Encoding(false, true)));
        Assert.Equal([0x01, 0x02, 0x03], File.ReadAllBytes(bytesPath));
        Assert.Equal("async", File.ReadAllText(asyncPath, new UTF8Encoding(false, true)));
        Assert.False(File.ReadAllBytes(textPath).AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }));
    }

    [Fact]
    [Trait("Size", "Medium")]
    public async Task WriteFileAsync_ThrowsBeforeCreatingEntries_WhenCancellationIsAlreadyRequested ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-io", "pre-canceled-write");
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => scope.WriteFileAsync("canceled/value.txt", "value", cancellation.Token));

        Assert.False(Directory.Exists(scope.GetPath("canceled")));
        Assert.False(File.Exists(scope.GetPath("canceled/value.txt")));
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void Dispose_EnforcesSharedRootLifetimeAndIsIdempotent ()
    {
        TestDirectoryScope root = TestDirectories.CreateTempScope("testing-io", "child-lifetime");
        TestDirectoryScope disposedChild = root.GetDirectory("disposed-child");
        TestDirectoryScope activeChild = root.GetDirectory("active-child");
        string rootPath = root.FullPath;

        try
        {
            Assert.False(Directory.Exists(disposedChild.FullPath));
            disposedChild.CreateDirectory("leaf");

            disposedChild.Dispose();
            disposedChild.Dispose();

            Assert.Throws<ObjectDisposedException>(() => disposedChild.GetPath("after-dispose"));
            Assert.True(Directory.Exists(rootPath));
            Assert.True(Directory.Exists(Path.Combine(rootPath, "disposed-child", "leaf")));
            Assert.Equal(Path.Combine(rootPath, "still-active"), root.GetPath("still-active"));

            root.Dispose();
            root.Dispose();

            Assert.False(Directory.Exists(rootPath));
            Assert.Throws<ObjectDisposedException>(() => root.GetPath("after-dispose"));
            Assert.Throws<ObjectDisposedException>(() => activeChild.GetPath("after-root-dispose"));

            activeChild.Dispose();
            activeChild.Dispose();
        }
        finally
        {
            activeChild.Dispose();
            disposedChild.Dispose();
            root.Dispose();
        }
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void Preserve_PreventsRootCleanupFromChildScope ()
    {
        TestDirectoryScope root = TestDirectories.CreateTempScope("testing-io", "preserve");
        string rootPath = root.FullPath;

        try
        {
            TestDirectoryScope child = root.GetDirectory("nested");
            child.Preserve();
            root.Dispose();

            Assert.True(Directory.Exists(rootPath));
        }
        finally
        {
            Directory.Delete(rootPath, recursive: true);
        }
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void Dispose_DeletesScopeContainingReadOnlyFile ()
    {
        string rootPath;
        using (TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-io", "read-only-cleanup"))
        {
            rootPath = scope.FullPath;
            string filePath = scope.WriteFile("objects/read-only.txt", string.Empty);
            File.SetAttributes(filePath, File.GetAttributes(filePath) | FileAttributes.ReadOnly);
        }

        Assert.False(Directory.Exists(rootPath));
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void Dispose_DeletesExternalDirectoryLinkWithoutDeletingTarget ()
    {
        using TestDirectoryScope externalScope = TestDirectories.CreateTempScope("testing-io", "external-link-target");
        string targetDirectory = externalScope.CreateDirectory("target");
        string sentinelPath = externalScope.WriteFile("target/sentinel.txt", "sentinel");

        TestDirectoryScope subject = TestDirectories.CreateTempScope("testing-io", "external-directory-link");
        string subjectPath = subject.FullPath;
        string symbolicLinkPath = subject.GetPath("external");

        try
        {
            Directory.CreateSymbolicLink(symbolicLinkPath, targetDirectory);
            Assert.Equal("sentinel", File.ReadAllText(Path.Combine(symbolicLinkPath, "sentinel.txt")));

            subject.Dispose();

            Assert.False(Directory.Exists(subjectPath));
            Assert.False(Directory.Exists(symbolicLinkPath));
            Assert.True(File.Exists(sentinelPath));
            Assert.Equal("sentinel", File.ReadAllText(sentinelPath));
        }
        finally
        {
            subject.Dispose();
        }
    }
}
