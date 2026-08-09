using System.Text.Json;
using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.Json;

/// <summary> Provides fluent assertions for one <see cref="JsonElement" /> and its descendants. </summary>
public sealed class JsonAssertion
{
    private readonly JsonAssertionContext context;

    internal JsonAssertion (JsonElement root)
        : this(new JsonAssertionContext(root, "$"))
    {
    }

    private JsonAssertion (JsonAssertionContext context)
    {
        this.context = context;
    }

    /// <summary> Asserts that a property path can be resolved from the current value. </summary>
    /// <param name="propertyPath"> A dot-separated property path with optional zero-based array indices. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasProperty (string propertyPath)
    {
        JsonPathResolver.ResolvePropertyOrThrow(context, propertyPath);
        return this;
    }

    /// <summary> Resolves a property path and applies nested assertions to its value. </summary>
    /// <param name="propertyPath"> A dot-separated property path with optional zero-based array indices. </param>
    /// <param name="assertion"> The assertions to apply to the resolved value. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasProperty (string propertyPath, Action<JsonAssertion> assertion)
    {
        ApplyNestedAssertion(assertion, JsonPathResolver.ResolvePropertyOrThrow(context, propertyPath));
        return this;
    }

    /// <summary> Resolves an array property and applies nested assertions to one element. </summary>
    /// <param name="propertyPath"> A dot-separated path to an array property. </param>
    /// <param name="index"> The zero-based array index. </param>
    /// <param name="assertion"> The assertions to apply to the selected element. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasProperty (string propertyPath, int index, Action<JsonAssertion> assertion)
    {
        JsonAssertionContext property = JsonPathResolver.ResolvePropertyOrThrow(context, propertyPath);
        ApplyNestedAssertion(assertion, JsonPathResolver.ResolveIndexOrThrow(property, index));
        return this;
    }

    /// <summary> Asserts that the current array contains an index. </summary>
    /// <param name="index"> The zero-based array index. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasIndex (int index)
    {
        JsonPathResolver.ResolveIndexOrThrow(context, index);
        return this;
    }

    /// <summary> Selects an element from the current array and applies nested assertions. </summary>
    /// <param name="index"> The zero-based array index. </param>
    /// <param name="assertion"> The assertions to apply to the selected element. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasIndex (int index, Action<JsonAssertion> assertion)
    {
        ApplyNestedAssertion(assertion, JsonPathResolver.ResolveIndexOrThrow(context, index));
        return this;
    }

    /// <summary> Asserts that every supplied property path can be resolved. </summary>
    /// <param name="propertyPaths"> The property paths to resolve. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasProperties (params string[] propertyPaths)
    {
        if (propertyPaths is null || propertyPaths.Length == 0)
        {
            throw new XunitException("At least one property path is required.");
        }

        foreach (string propertyPath in propertyPaths)
        {
            JsonPathResolver.ResolvePropertyOrThrow(context, propertyPath);
        }

        return this;
    }

    /// <summary> Asserts the value kind of a resolved property path. </summary>
    /// <param name="propertyPath"> The property path to resolve. </param>
    /// <param name="expected"> The expected value kind. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasValueKind (string propertyPath, JsonValueKind expected)
    {
        JsonValueAssertion.AssertValueKind(JsonPathResolver.ResolvePropertyOrThrow(context, propertyPath), expected);
        return this;
    }

    /// <summary> Asserts the value kind of the current value. </summary>
    /// <param name="expected"> The expected value kind. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasValueKind (JsonValueKind expected)
    {
        JsonValueAssertion.AssertValueKind(context, expected);
        return this;
    }

    /// <summary> Asserts the string or null value of a resolved property path. </summary>
    /// <param name="propertyPath"> The property path to resolve. </param>
    /// <param name="expected"> The expected string, or <see langword="null" /> to require a JSON null value. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasString (string propertyPath, string? expected)
    {
        JsonValueAssertion.AssertString(JsonPathResolver.ResolvePropertyOrThrow(context, propertyPath), expected);
        return this;
    }

    /// <summary> Asserts the string or null value of the current value. </summary>
    /// <param name="expected"> The expected string, or <see langword="null" /> to require a JSON null value. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasString (string? expected)
    {
        JsonValueAssertion.AssertString(context, expected);
        return this;
    }

    /// <summary> Asserts the 32-bit integer value of a resolved property path. </summary>
    /// <param name="propertyPath"> The property path to resolve. </param>
    /// <param name="expected"> The expected integer. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasInt32 (string propertyPath, int expected)
    {
        JsonValueAssertion.AssertInt32(JsonPathResolver.ResolvePropertyOrThrow(context, propertyPath), expected);
        return this;
    }

    /// <summary> Asserts the 32-bit integer value of the current value. </summary>
    /// <param name="expected"> The expected integer. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasInt32 (int expected)
    {
        JsonValueAssertion.AssertInt32(context, expected);
        return this;
    }

    /// <summary> Asserts the Boolean value of a resolved property path. </summary>
    /// <param name="propertyPath"> The property path to resolve. </param>
    /// <param name="expected"> The expected Boolean. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasBoolean (string propertyPath, bool expected)
    {
        JsonValueAssertion.AssertBoolean(JsonPathResolver.ResolvePropertyOrThrow(context, propertyPath), expected);
        return this;
    }

    /// <summary> Asserts the Boolean value of the current value. </summary>
    /// <param name="expected"> The expected Boolean. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasBoolean (bool expected)
    {
        JsonValueAssertion.AssertBoolean(context, expected);
        return this;
    }

    /// <summary> Asserts that a resolved property path contains JSON null. </summary>
    /// <param name="propertyPath"> The property path to resolve. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion IsNull (string propertyPath)
    {
        JsonValueAssertion.AssertNull(JsonPathResolver.ResolvePropertyOrThrow(context, propertyPath));
        return this;
    }

    /// <summary> Asserts that the current value is JSON null. </summary>
    /// <returns> This assertion. </returns>
    public JsonAssertion IsNull ()
    {
        JsonValueAssertion.AssertNull(context);
        return this;
    }

    /// <summary> Asserts the array length of a resolved property path. </summary>
    /// <param name="propertyPath"> The property path to resolve. </param>
    /// <param name="expected"> The expected non-negative length. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasArrayLength (string propertyPath, int expected)
    {
        JsonValueAssertion.AssertArrayLength(JsonPathResolver.ResolvePropertyOrThrow(context, propertyPath), expected);
        return this;
    }

    /// <summary> Asserts the array length of the current value. </summary>
    /// <param name="expected"> The expected non-negative length. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion HasArrayLength (int expected)
    {
        JsonValueAssertion.AssertArrayLength(context, expected);
        return this;
    }

    /// <summary> Asserts the current value against a small in-memory structural schema. </summary>
    /// <param name="schema"> The schema to apply. </param>
    /// <param name="schemaName"> An optional diagnostic name included in a failure. </param>
    /// <returns> This assertion. </returns>
    public JsonAssertion MatchesSchema (JsonSchemaNode schema, string? schemaName = null)
    {
        ArgumentNullException.ThrowIfNull(schema);

        IReadOnlyList<string> errors = JsonSchemaValidator.Validate(context.Value, schema, context.Path);
        if (errors.Count > 0)
        {
            throw new XunitException(JsonSchemaValidationMessageBuilder.Build(errors, schemaName));
        }

        return this;
    }

    private static void ApplyNestedAssertion (
        Action<JsonAssertion> assertion,
        JsonAssertionContext nestedContext)
    {
        ArgumentNullException.ThrowIfNull(assertion);
        assertion(new JsonAssertion(nestedContext));
    }
}
