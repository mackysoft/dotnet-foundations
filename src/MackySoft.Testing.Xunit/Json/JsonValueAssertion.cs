using System.Text.Json;
using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.Json;

internal static class JsonValueAssertion
{
    public static void AssertValueKind (JsonAssertionContext context, JsonValueKind expected)
    {
        if (context.Value.ValueKind != expected)
        {
            throw new XunitException(
                $"JSON path '{context.Path}' expected kind '{expected}' but was '{context.Value.ValueKind}'.");
        }
    }

    public static void AssertString (JsonAssertionContext context, string? expected)
    {
        if (expected is null)
        {
            AssertNull(context);
            return;
        }

        if (context.Value.ValueKind != JsonValueKind.String)
        {
            throw new XunitException(
                $"JSON path '{context.Path}' expected string but was '{context.Value.ValueKind}'.");
        }

        string? actual = context.Value.GetString();
        if (!string.Equals(actual, expected, StringComparison.Ordinal))
        {
            throw new XunitException(
                $"JSON path '{context.Path}' expected string '{expected}' but was '{actual}'.");
        }
    }

    public static void AssertInt32 (JsonAssertionContext context, int expected)
    {
        if (context.Value.ValueKind != JsonValueKind.Number)
        {
            throw new XunitException(
                $"JSON path '{context.Path}' expected number but was '{context.Value.ValueKind}'.");
        }

        if (!context.Value.TryGetInt32(out int actual))
        {
            throw new XunitException(
                $"JSON path '{context.Path}' expected Int32-compatible number but was '{context.Value.GetRawText()}'.");
        }

        if (actual != expected)
        {
            throw new XunitException($"JSON path '{context.Path}' expected Int32 '{expected}' but was '{actual}'.");
        }
    }

    public static void AssertBoolean (JsonAssertionContext context, bool expected)
    {
        if (context.Value.ValueKind is not JsonValueKind.True and not JsonValueKind.False)
        {
            throw new XunitException(
                $"JSON path '{context.Path}' expected boolean but was '{context.Value.ValueKind}'.");
        }

        bool actual = context.Value.GetBoolean();
        if (actual != expected)
        {
            throw new XunitException($"JSON path '{context.Path}' expected boolean '{expected}' but was '{actual}'.");
        }
    }

    public static void AssertNull (JsonAssertionContext context)
    {
        if (context.Value.ValueKind != JsonValueKind.Null)
        {
            throw new XunitException(
                $"JSON path '{context.Path}' expected null but was '{context.Value.ValueKind}'.");
        }
    }

    public static void AssertArrayLength (JsonAssertionContext context, int expected)
    {
        if (expected < 0)
        {
            throw new XunitException("Expected array length must be non-negative.");
        }

        if (context.Value.ValueKind != JsonValueKind.Array)
        {
            throw new XunitException(
                $"JSON path '{context.Path}' expected array but was '{context.Value.ValueKind}'.");
        }

        int actual = context.Value.GetArrayLength();
        if (actual != expected)
        {
            throw new XunitException($"JSON path '{context.Path}' expected array length '{expected}' but was '{actual}'.");
        }
    }
}
