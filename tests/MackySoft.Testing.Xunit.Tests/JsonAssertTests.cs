using System.Text.Json;
using MackySoft.Testing.Xunit.Json;
using Xunit.Sdk;

namespace MackySoft.Testing.Xunit.Tests;

public sealed class JsonAssertTests
{
    [Fact]
    [Trait("Size", "Small")]
    public void For_CanAssertNestedPropertiesAndArrayIndices ()
    {
        using JsonDocument document = JsonDocument.Parse(
            """
            {
              "status": "pass",
              "error": null,
              "counts": { "failed": 1 },
              "tests": [
                { "name": "first", "passed": true },
                { "name": "second", "passed": false }
              ]
            }
            """);

        JsonAssert.For(document.RootElement)
            .HasString("status", "pass")
            .IsNull("error")
            .HasInt32("counts.failed", 1)
            .HasArrayLength("tests", 2)
            .HasProperty("tests", 1, static test => test
                .HasString("name", "second")
                .HasBoolean("passed", false));
    }

    [Fact]
    [Trait("Size", "Small")]
    public void MatchesSchema_ReportsAllStructuralFailuresWithPaths ()
    {
        using JsonDocument document = JsonDocument.Parse("""{"status":"pass","extra":true}""");
        JsonSchemaNode schema = JsonSchemaNode.Object(
            static root => root
                .Required("status", JsonSchemaNode.Value(JsonSchemaType.String))
                .Required("count", JsonSchemaNode.Value(JsonSchemaType.Int32)),
            allowAdditionalProperties: false);

        XunitException exception = Assert.Throws<XunitException>(
            () => JsonAssert.For(document.RootElement).MatchesSchema(schema, "result"));

        Assert.Contains("schema=result", exception.Message, StringComparison.Ordinal);
        Assert.Contains("path '$.count' is missing", exception.Message, StringComparison.Ordinal);
        Assert.Contains("path '$.extra' is not allowed", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Size", "Small")]
    public void MatchesSchema_AcceptsArrayTypesWithoutAnElementConstraint ()
    {
        using JsonDocument document = JsonDocument.Parse("""[1,"two",null,{}]""");

        JsonAssert.For(document.RootElement)
            .MatchesSchema(JsonSchemaNode.Value(JsonSchemaType.Array))
            .MatchesSchema(JsonSchemaNode.Union(JsonSchemaType.String, JsonSchemaType.Array));
    }

    [Fact]
    [Trait("Size", "Small")]
    public void MatchesSchema_ReportsAnArrayElementThatViolatesTheItemConstraint ()
    {
        using JsonDocument document = JsonDocument.Parse("""[1,"two"]""");
        JsonSchemaNode schema = JsonSchemaNode.Array(JsonSchemaNode.Value(JsonSchemaType.Int32));

        XunitException exception = Assert.Throws<XunitException>(
            () => JsonAssert.For(document.RootElement).MatchesSchema(schema));

        Assert.Contains("path '$[1]'", exception.Message, StringComparison.Ordinal);
        Assert.Contains("but was String", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{\"value\":1,\"value\":2}", "$")]
    [InlineData("{\"nested\":{\"value\":1,\"value\":2}}", "$.nested")]
    [InlineData("[{\"value\":1,\"value\":2}]", "$[0]")]
    [Trait("Size", "Small")]
    public void For_RejectsDuplicateObjectProperties (string json, string objectPath)
    {
        using JsonDocument document = JsonDocument.Parse(json);

        XunitException exception = Assert.Throws<XunitException>(
            () => JsonAssert.For(document.RootElement));

        Assert.Contains($"path '{objectPath}'", exception.Message, StringComparison.Ordinal);
        Assert.Contains("duplicate property 'value'", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Size", "Small")]
    public void ParseMultilineObject_ReturnsAMultilineJsonObject ()
    {
        using JsonDocument document = JsonAssert.ParseMultilineObject(
            """
            {
              "status": "pass"
            }
            """);

        Assert.Equal(JsonValueKind.Object, document.RootElement.ValueKind);
        Assert.Equal("pass", document.RootElement.GetProperty("status").GetString());
    }

    [Theory]
    [InlineData("{\"status\":\"pass\"}")]
    [InlineData("[\n  1\n]")]
    [InlineData("{\n  \"status\":\n}")]
    [Trait("Size", "Small")]
    public void ParseMultilineObject_Throws_WhenInputDoesNotSatisfyTheContract (string json)
    {
        Assert.Throws<XunitException>(() => JsonAssert.ParseMultilineObject(json));
    }
}
