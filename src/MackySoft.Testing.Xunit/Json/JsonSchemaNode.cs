namespace MackySoft.Testing.Xunit.Json;

/// <summary> Describes the JSON structure required by a test assertion. </summary>
/// <remarks>
/// This type is a small in-memory assertion model. It does not parse or implement the JSON Schema specification.
/// </remarks>
public sealed class JsonSchemaNode
{
    private JsonSchemaNode (
        IReadOnlyList<JsonSchemaType> types,
        IReadOnlyDictionary<string, JsonSchemaProperty>? properties,
        JsonSchemaNode? itemSchema,
        bool allowAdditionalProperties)
    {
        Types = types;
        Properties = properties;
        ItemSchema = itemSchema;
        AllowAdditionalProperties = allowAdditionalProperties;
    }

    internal IReadOnlyList<JsonSchemaType> Types { get; }

    internal IReadOnlyDictionary<string, JsonSchemaProperty>? Properties { get; }

    internal JsonSchemaNode? ItemSchema { get; }

    internal bool AllowAdditionalProperties { get; }

    /// <summary> Creates a schema that accepts one JSON value type. </summary>
    /// <param name="type"> The accepted type. </param>
    /// <returns> A value schema. </returns>
    /// <exception cref="ArgumentOutOfRangeException"> Thrown when <paramref name="type" /> is undefined. </exception>
    /// <remarks>
    /// <see cref="JsonSchemaType.Array" /> accepts arrays without constraining their elements.
    /// Use <see cref="Array(JsonSchemaNode)" /> to apply a schema to every element.
    /// </remarks>
    public static JsonSchemaNode Value (JsonSchemaType type)
    {
        ValidateType(type, nameof(type));
        return new JsonSchemaNode([type], properties: null, itemSchema: null, allowAdditionalProperties: true);
    }

    /// <summary> Creates a schema that accepts any one of several JSON value types. </summary>
    /// <param name="types"> The distinct accepted types. </param>
    /// <returns> A union value schema. </returns>
    /// <exception cref="ArgumentException"> Thrown when no types are supplied or a type is repeated. </exception>
    /// <exception cref="ArgumentOutOfRangeException"> Thrown when a supplied type is undefined. </exception>
    /// <remarks>
    /// When <paramref name="types" /> includes <see cref="JsonSchemaType.Array" />, array elements are not constrained.
    /// Use <see cref="Array(JsonSchemaNode)" /> to apply a schema to every element.
    /// </remarks>
    public static JsonSchemaNode Union (params JsonSchemaType[] types)
    {
        if (types is null || types.Length == 0)
        {
            throw new ArgumentException("At least one type is required.", nameof(types));
        }

        HashSet<JsonSchemaType> uniqueTypes = [];
        foreach (JsonSchemaType type in types)
        {
            ValidateType(type, nameof(types));
            if (!uniqueTypes.Add(type))
            {
                throw new ArgumentException($"Type '{type}' is declared more than once.", nameof(types));
            }
        }

        return new JsonSchemaNode(
            System.Array.AsReadOnly((JsonSchemaType[])types.Clone()),
            properties: null,
            itemSchema: null,
            allowAdditionalProperties: true);
    }

    /// <summary> Creates an object schema from property declarations. </summary>
    /// <param name="configure"> The declarations applied to a new object schema builder. </param>
    /// <param name="allowAdditionalProperties">
    /// <see langword="true" /> to allow undeclared properties; otherwise <see langword="false" />.
    /// </param>
    /// <returns> An object schema. </returns>
    /// <exception cref="ArgumentNullException"> Thrown when <paramref name="configure" /> is <see langword="null" />. </exception>
    public static JsonSchemaNode Object (
        Action<JsonObjectSchemaBuilder> configure,
        bool allowAdditionalProperties = true)
    {
        ArgumentNullException.ThrowIfNull(configure);

        JsonObjectSchemaBuilder builder = new();
        configure(builder);
        return new JsonSchemaNode(
            [JsonSchemaType.Object],
            builder.Build(),
            itemSchema: null,
            allowAdditionalProperties);
    }

    /// <summary> Creates an array schema whose elements must match one schema. </summary>
    /// <param name="itemSchema"> The schema applied to every array element. </param>
    /// <returns> An array schema. </returns>
    /// <exception cref="ArgumentNullException"> Thrown when <paramref name="itemSchema" /> is <see langword="null" />. </exception>
    public static JsonSchemaNode Array (JsonSchemaNode itemSchema)
    {
        ArgumentNullException.ThrowIfNull(itemSchema);
        return new JsonSchemaNode(
            [JsonSchemaType.Array],
            properties: null,
            itemSchema,
            allowAdditionalProperties: true);
    }

    private static void ValidateType (JsonSchemaType type, string parameterName)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(parameterName, type, "JSON schema type is undefined.");
        }
    }
}
