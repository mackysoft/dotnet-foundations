using MackySoft.Testing.IO;
using MackySoft.Testing.Xunit.Json;
using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.Tests;

public sealed class GoldenJsonAssertTests
{
    [Fact]
    [Trait("Size", "Medium")]
    public void EqualFile_Succeeds_WhenJsonTextExactlyMatches ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "golden-match");
        string expectedPath = scope.WriteFile("expected.json", "{\n  \"status\": \"pass\"\n}\n");

        GoldenJsonAssert.EqualFile(expectedPath, "{\n  \"status\": \"pass\"\n}\n");
    }

    [Fact]
    [Trait("Size", "Medium")]
    public void EqualFile_Throws_WhenExpectedFileStartsWithUtf8ByteOrderMark ()
    {
        using TestDirectoryScope scope = TestDirectories.CreateTempScope("testing-xunit", "golden-bom");
        string expectedPath = scope.WriteBytes(
            "expected.json",
            [0xEF, 0xBB, 0xBF, (byte)'{', (byte)'}']);

        XunitException exception = Assert.Throws<XunitException>(
            () => GoldenJsonAssert.EqualFile(expectedPath, "{}"));

        Assert.Contains("UTF-8 byte order mark", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Size", "Small")]
    public void Equal_ReportsTheFirstTextDifference ()
    {
        XunitException exception = Assert.Throws<XunitException>(
            static () => GoldenJsonAssert.Equal("{\n  \"value\": 1\n}\n", "{\n  \"value\": 2\n}\n"));

        Assert.Contains("Golden JSON mismatch", exception.Message, StringComparison.Ordinal);
        Assert.Contains("line=2", exception.Message, StringComparison.Ordinal);
        Assert.Contains("expectedChar='1'", exception.Message, StringComparison.Ordinal);
        Assert.Contains("actualChar='2'", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Size", "Small")]
    public void Equal_RejectsInvalidExpectedAndActualJson ()
    {
        XunitException expectedException = Assert.Throws<XunitException>(
            static () => GoldenJsonAssert.Equal("{", "{}", "expected.json"));
        XunitException actualException = Assert.Throws<XunitException>(
            static () => GoldenJsonAssert.Equal("{}", "{"));

        Assert.Contains("Expected golden JSON is invalid", expectedException.Message, StringComparison.Ordinal);
        Assert.Contains("expected.json", expectedException.Message, StringComparison.Ordinal);
        Assert.Contains("Actual JSON is invalid", actualException.Message, StringComparison.Ordinal);
    }
}
