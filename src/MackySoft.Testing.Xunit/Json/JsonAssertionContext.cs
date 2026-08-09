using System.Text.Json;

namespace MackySoft.Testing.Xunit.Json;

internal readonly record struct JsonAssertionContext (
    JsonElement Value,
    string Path);
