using System.Text;
using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.Json;

internal static class JsonFileReader
{
    private static readonly UTF8Encoding StrictUtf8 = new(
        encoderShouldEmitUTF8Identifier: false,
        throwOnInvalidBytes: true);

    private static readonly byte[] Utf8ByteOrderMark = [0xEF, 0xBB, 0xBF];

    public static string ReadUtf8WithoutByteOrderMark (string jsonPath)
    {
        if (string.IsNullOrWhiteSpace(jsonPath))
        {
            throw new XunitException("Expected golden JSON path must not be null or whitespace.");
        }

        if (!File.Exists(jsonPath))
        {
            throw new XunitException($"Expected golden JSON file was not found: {jsonPath}");
        }

        byte[] bytes = File.ReadAllBytes(jsonPath);
        if (bytes.AsSpan().StartsWith(Utf8ByteOrderMark))
        {
            throw new XunitException(
                $"Expected golden JSON file must not start with a UTF-8 byte order mark. path='{jsonPath}'");
        }

        try
        {
            return StrictUtf8.GetString(bytes);
        }
        catch (DecoderFallbackException exception)
        {
            throw new XunitException(
                $"Expected golden JSON file is not valid UTF-8. path='{jsonPath}'. {exception.Message}");
        }
    }
}
