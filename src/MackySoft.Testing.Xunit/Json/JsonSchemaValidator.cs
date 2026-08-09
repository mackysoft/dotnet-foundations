using System.Text.Json;

namespace MackySoft.Testing.Xunit.Json;

internal static class JsonSchemaValidator
{
    private static readonly IReadOnlyDictionary<string, JsonSchemaProperty> EmptyProperties =
        new Dictionary<string, JsonSchemaProperty>();

    public static IReadOnlyList<string> Validate (JsonElement element, JsonSchemaNode schema, string path)
    {
        List<string> errors = [];
        ValidateAgainstSchema(element, schema, path, errors);
        return errors;
    }

    private static void ValidateAgainstSchema (
        JsonElement element,
        JsonSchemaNode schema,
        string path,
        List<string> errors)
    {
        if (!MatchesAnyType(element, schema.Types))
        {
            errors.Add(
                $"path '{path}' expected one of [{string.Join(", ", schema.Types)}] but was {DescribeActualType(element)}.");
            return;
        }

        if (schema.Types.Contains(JsonSchemaType.Object) && element.ValueKind == JsonValueKind.Object)
        {
            ValidateObject(element, schema, path, errors);
        }

        if (schema.Types.Contains(JsonSchemaType.Array) && element.ValueKind == JsonValueKind.Array)
        {
            ValidateArray(element, schema, path, errors);
        }
    }

    private static void ValidateObject (
        JsonElement element,
        JsonSchemaNode schema,
        string path,
        List<string> errors)
    {
        IReadOnlyDictionary<string, JsonSchemaProperty> properties = schema.Properties ?? EmptyProperties;
        foreach ((string propertyName, JsonSchemaProperty propertySchema) in properties)
        {
            string propertyPath = $"{path}.{propertyName}";
            if (!element.TryGetProperty(propertyName, out JsonElement propertyValue))
            {
                if (propertySchema.Required)
                {
                    errors.Add($"path '{propertyPath}' is missing.");
                }

                continue;
            }

            ValidateAgainstSchema(propertyValue, propertySchema.Schema, propertyPath, errors);
        }

        if (!schema.AllowAdditionalProperties)
        {
            foreach (JsonProperty property in element.EnumerateObject())
            {
                if (!properties.ContainsKey(property.Name))
                {
                    errors.Add($"path '{path}.{property.Name}' is not allowed by schema.");
                }
            }
        }
    }

    private static void ValidateArray (
        JsonElement element,
        JsonSchemaNode schema,
        string path,
        List<string> errors)
    {
        JsonSchemaNode? itemSchema = schema.ItemSchema;
        if (itemSchema is null)
        {
            return;
        }

        int index = 0;
        foreach (JsonElement item in element.EnumerateArray())
        {
            ValidateAgainstSchema(item, itemSchema, $"{path}[{index}]", errors);
            index++;
        }
    }

    private static bool MatchesAnyType (JsonElement element, IReadOnlyList<JsonSchemaType> types)
    {
        foreach (JsonSchemaType type in types)
        {
            if (MatchesType(element, type))
            {
                return true;
            }
        }

        return false;
    }

    private static bool MatchesType (JsonElement element, JsonSchemaType type)
    {
        return type switch
        {
            JsonSchemaType.Object => element.ValueKind == JsonValueKind.Object,
            JsonSchemaType.Array => element.ValueKind == JsonValueKind.Array,
            JsonSchemaType.String => element.ValueKind == JsonValueKind.String,
            JsonSchemaType.Int32 => element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out _),
            JsonSchemaType.Boolean => element.ValueKind is JsonValueKind.True or JsonValueKind.False,
            JsonSchemaType.Null => element.ValueKind == JsonValueKind.Null,
            _ => false,
        };
    }

    private static string DescribeActualType (JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Number && !element.TryGetInt32(out _))
        {
            return "Number(non-Int32)";
        }

        return element.ValueKind.ToString();
    }
}
