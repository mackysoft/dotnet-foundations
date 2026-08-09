namespace MackySoft.Testing.Xunit.Json;

internal sealed record JsonSchemaProperty (
    JsonSchemaNode Schema,
    bool Required);
