using System.Text.Json;
using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.Json;

internal static class JsonObjectPropertyUniquenessAssert
{
    public static void AssertUnique (JsonElement root)
    {
        AssertUnique(root, "$");
    }

    private static void AssertUnique (JsonElement value, string path)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            AssertUniqueObject(value, path);
            return;
        }

        if (value.ValueKind == JsonValueKind.Array)
        {
            AssertUniqueArray(value, path);
        }
    }

    private static void AssertUniqueObject (JsonElement value, string path)
    {
        HashSet<string> propertyNames = new(StringComparer.Ordinal);
        foreach (JsonProperty property in value.EnumerateObject())
        {
            if (!propertyNames.Add(property.Name))
            {
                throw new XunitException(
                    $"JSON object at path '{path}' contains duplicate property '{property.Name}'.");
            }

            AssertUnique(property.Value, $"{path}.{property.Name}");
        }
    }

    private static void AssertUniqueArray (JsonElement value, string path)
    {
        int index = 0;
        foreach (JsonElement item in value.EnumerateArray())
        {
            AssertUnique(item, $"{path}[{index}]");
            index++;
        }
    }
}
