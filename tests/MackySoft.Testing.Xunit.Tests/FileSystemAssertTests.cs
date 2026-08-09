using MackySoft.Testing.IO;
using MackySoft.Testing.Xunit.IO;
using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.Tests;

public sealed class FileSystemAssertTests
{
    [Fact]
    [Trait("Size", "Medium")]
    public void Exists_UsesTheRequestedEntryKind ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "entry-kind");
        string directoryPath = scope.CreateDirectory("directory");
        string filePath = scope.WriteFile("file.txt", string.Empty);

        Assert.Throws<XunitException>(() => FileSystemAssert.ForFile(directoryPath).Exists());
        Assert.Throws<XunitException>(() => FileSystemAssert.ForDirectory(filePath).Exists());
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void DirectoryAssertion_CanAssertAnExactRecursiveStructure ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "recursive-structure");
        scope.WriteFile("run/meta.json", "{}");
        scope.WriteFile("run/logs/output.log", "log");

        FileSystemAssert.ForDirectory(scope.FullPath)
            .HasDirectory(
                "run",
                static run => run
                    .HasFile("meta.json", static file => file.HasExtension("json"))
                    .HasDirectory(
                        "logs",
                        static logs => logs
                            .HasFile("output.log")
                            .MatchesExactly())
                    .MatchesExactly())
            .MatchesExactly();
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void MatchesExactly_Throws_WhenDirectoryContainsUnexpectedEntry ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "unexpected-entry");
        scope.WriteFile("unexpected.txt", string.Empty);

        XunitException exception = Assert.Throws<XunitException>(
            () => FileSystemAssert.ForDirectory(scope.FullPath).MatchesExactly());

        Assert.Contains("unexpected file 'unexpected.txt'", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("nested/file.txt")]
    [InlineData("nested\\file.txt")]
    [Trait("Size", "Medium")]
    public void HasFile_Throws_WhenChildNameIsNotASinglePortableSegment (string childName)
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "portable-child-name");

        Assert.Throws<XunitException>(
            () => FileSystemAssert.ForDirectory(scope.FullPath).HasFile(childName));
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void IsUnderDirectory_RejectsSiblingWithSharedTextPrefix ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "path-boundary");
        string parent = scope.CreateDirectory("parent");
        string sibling = scope.CreateDirectory("parent-sibling");

        Assert.Throws<XunitException>(
            () => FileSystemAssert.ForPath(sibling).IsUnderDirectory(parent));
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void DoesNotExist_AcceptsMissingEntryUnderMissingParent ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "missing-entry");

        FileSystemAssert.ForPath(scope.GetPath("missing-parent/missing-entry"))
            .DoesNotExist();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Size", "Medium")]
    public void DoesNotExist_Throws_WhenBrokenSymbolicLinkEntryExists (bool directoryLink)
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "broken-link-exists");
        string missingTargetPath = scope.GetPath(directoryLink ? "missing-directory" : "missing-file.txt");
        string symbolicLinkPath = scope.GetPath(directoryLink ? "directory-link" : "file-link");
        if (directoryLink)
        {
            Directory.CreateSymbolicLink(symbolicLinkPath, missingTargetPath);
        }
        else
        {
            File.CreateSymbolicLink(symbolicLinkPath, missingTargetPath);
        }

        XunitException exception = Assert.Throws<XunitException>(
            () => FileSystemAssert.ForPath(symbolicLinkPath).DoesNotExist());

        Assert.Contains(symbolicLinkPath, exception.Message, StringComparison.Ordinal);
        Assert.Contains("symbolic link", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void MatchesExactly_ReportsAnUnexpectedBrokenSymbolicLink ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "broken-link-exact-match");
        string symbolicLinkPath = scope.GetPath("broken-link");
        File.CreateSymbolicLink(symbolicLinkPath, scope.GetPath("missing-target"));

        XunitException exception = Assert.Throws<XunitException>(
            () => FileSystemAssert.ForDirectory(scope.FullPath).MatchesExactly());

        Assert.Contains(scope.FullPath, exception.Message, StringComparison.Ordinal);
        Assert.Contains("symbolic link", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void EqualsNormalized_NormalizesMacOSPrivateDirectoryAlias ()
    {
        if (!OperatingSystem.IsMacOS())
        {
            return;
        }

        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "macos-private-alias");
        string privatePath = scope.FullPath.StartsWith("/private/", StringComparison.Ordinal)
            ? scope.FullPath
            : $"/private{scope.FullPath}";
        string aliasPath = privatePath["/private".Length..];
        Assert.True(Directory.Exists(privatePath));
        Assert.True(Directory.Exists(aliasPath));

        FileSystemAssert.ForPath(privatePath).EqualsNormalized(aliasPath);
    }
}
