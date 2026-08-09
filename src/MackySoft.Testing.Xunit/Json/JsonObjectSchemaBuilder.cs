using System.Collections.ObjectModel;

namespace MackySoft.Testing.Xunit.Json;

/// <summary> Declares properties for an in-memory JSON object assertion schema. </summary>
public sealed class JsonObjectSchemaBuilder
{
    private readonly Dictionary<string, JsonSchemaProperty> properties = new(StringComparer.Ordinal);

    internal JsonObjectSchemaBuilder ()
    {
    }

    /// <summary> Adds a required property. </summary>
    /// <param name="propertyName"> The exact JSON property name. </param>
    /// <param name="schema"> The schema applied to the property value. </param>
    /// <returns> This builder. </returns>
    public JsonObjectSchemaBuilder Required (string propertyName, JsonSchemaNode schema)
    {
        AddProperty(propertyName, schema, required: true);
        return this;
    }

    /// <summary> Adds an optional property that is validated when present. </summary>
    /// <param name="propertyName"> The exact JSON property name. </param>
    /// <param name="schema"> The schema applied to the property value. </param>
    /// <returns> This builder. </returns>
    public JsonObjectSchemaBuilder Optional (string propertyName, JsonSchemaNode schema)
    {
        AddProperty(propertyName, schema, required: false);
        return this;
    }

    /// <summary> Adds a required object property. </summary>
    /// <param name="propertyName"> The exact JSON property name. </param>
    /// <param name="configure"> The nested object declarations. </param>
    /// <param name="allowAdditionalProperties"> Whether the nested object may contain undeclared properties. </param>
    /// <returns> This builder. </returns>
    public JsonObjectSchemaBuilder RequiredObject (
        string propertyName,
        Action<JsonObjectSchemaBuilder> configure,
        bool allowAdditionalProperties = true)
    {
        ArgumentNullException.ThrowIfNull(configure);
        return Required(propertyName, JsonSchemaNode.Object(configure, allowAdditionalProperties));
    }

    /// <summary> Adds an optional object property. </summary>
    /// <param name="propertyName"> The exact JSON property name. </param>
    /// <param name="configure"> The nested object declarations. </param>
    /// <param name="allowAdditionalProperties"> Whether the nested object may contain undeclared properties. </param>
    /// <returns> This builder. </returns>
    public JsonObjectSchemaBuilder OptionalObject (
        string propertyName,
        Action<JsonObjectSchemaBuilder> configure,
        bool allowAdditionalProperties = true)
    {
        ArgumentNullException.ThrowIfNull(configure);
        return Optional(propertyName, JsonSchemaNode.Object(configure, allowAdditionalProperties));
    }

    /// <summary> Adds a required array property. </summary>
    /// <param name="propertyName"> The exact JSON property name. </param>
    /// <param name="itemSchema"> The schema applied to every array element. </param>
    /// <returns> This builder. </returns>
    public JsonObjectSchemaBuilder RequiredArray (string propertyName, JsonSchemaNode itemSchema)
    {
        return Required(propertyName, JsonSchemaNode.Array(itemSchema));
    }

    /// <summary> Adds an optional array property. </summary>
    /// <param name="propertyName"> The exact JSON property name. </param>
    /// <param name="itemSchema"> The schema applied to every array element. </param>
    /// <returns> This builder. </returns>
    public JsonObjectSchemaBuilder OptionalArray (string propertyName, JsonSchemaNode itemSchema)
    {
        return Optional(propertyName, JsonSchemaNode.Array(itemSchema));
    }

    /// <summary> Adds a required array of objects. </summary>
    /// <param name="propertyName"> The exact JSON property name. </param>
    /// <param name="configure"> The object declarations applied to every array element. </param>
    /// <param name="allowAdditionalProperties"> Whether each object may contain undeclared properties. </param>
    /// <returns> This builder. </returns>
    public JsonObjectSchemaBuilder RequiredArrayOfObject (
        string propertyName,
        Action<JsonObjectSchemaBuilder> configure,
        bool allowAdditionalProperties = true)
    {
        ArgumentNullException.ThrowIfNull(configure);
        return Required(
            propertyName,
            JsonSchemaNode.Array(JsonSchemaNode.Object(configure, allowAdditionalProperties)));
    }

    /// <summary> Adds an optional array of objects. </summary>
    /// <param name="propertyName"> The exact JSON property name. </param>
    /// <param name="configure"> The object declarations applied to every array element. </param>
    /// <param name="allowAdditionalProperties"> Whether each object may contain undeclared properties. </param>
    /// <returns> This builder. </returns>
    public JsonObjectSchemaBuilder OptionalArrayOfObject (
        string propertyName,
        Action<JsonObjectSchemaBuilder> configure,
        bool allowAdditionalProperties = true)
    {
        ArgumentNullException.ThrowIfNull(configure);
        return Optional(
            propertyName,
            JsonSchemaNode.Array(JsonSchemaNode.Object(configure, allowAdditionalProperties)));
    }

    internal IReadOnlyDictionary<string, JsonSchemaProperty> Build ()
    {
        return new ReadOnlyDictionary<string, JsonSchemaProperty>(
            new Dictionary<string, JsonSchemaProperty>(properties, StringComparer.Ordinal));
    }

    private void AddProperty (string propertyName, JsonSchemaNode schema, bool required)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(propertyName);
        ArgumentNullException.ThrowIfNull(schema);

        if (!properties.TryAdd(propertyName, new JsonSchemaProperty(schema, required)))
        {
            throw new ArgumentException(
                $"Property '{propertyName}' is already defined in this schema.",
                nameof(propertyName));
        }
    }
}
