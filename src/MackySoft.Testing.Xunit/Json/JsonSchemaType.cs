namespace MackySoft.Testing.Xunit.Json;

/// <summary> Identifies a JSON value kind supported by the in-memory test schema. </summary>
public enum JsonSchemaType
{
    /// <summary> A JSON object. </summary>
    Object,

    /// <summary> A JSON array. </summary>
    Array,

    /// <summary> A JSON string. </summary>
    String,

    /// <summary> A JSON number exactly representable by <see cref="int" />. </summary>
    Int32,

    /// <summary> A JSON Boolean. </summary>
    Boolean,

    /// <summary> The JSON null literal. </summary>
    Null,
}
