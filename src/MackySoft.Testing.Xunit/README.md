# MackySoft.Testing.Xunit

[![NuGet](https://img.shields.io/nuget/v/MackySoft.Testing.Xunit?label=MackySoft.Testing.Xunit)](https://www.nuget.org/packages/MackySoft.Testing.Xunit) [![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/mackysoft/dotnet-foundations/blob/master/LICENSE)

`MackySoft.Testing.Xunit` provides xUnit assertions for filesystem and JSON test contracts.

The package targets `net8.0` and depends on `MackySoft.Testing.IO` and `xunit.assert`. Assertion failures include the inspected path or JSON location where applicable.

## Installation

Install a pinned version from nuget.org:

```bash
dotnet add package MackySoft.Testing.Xunit --version <version>
```

## Filesystem Assertions

```csharp
using MackySoft.Testing.Xunit.IO;

FileSystemAssert.ForFile(resultPath)
    .Exists()
    .IsUnderDirectory(testDirectory)
    .HasFileName("result.json")
    .HasExtension("json");

FileSystemAssert.ForDirectory(testDirectory)
    .HasDirectory("assets")
    .HasFile("result.json")
    .MatchesExactly();
```

Path equality and containment assertions normalize absolute paths, symbolic links, and macOS `/private` aliases before comparison. Directory child assertions use portable single-segment names and can require the exact immediate entry set.

## JSON Assertions

```csharp
using System.Text.Json;
using MackySoft.Testing.Xunit.Json;

using JsonDocument document = JsonDocument.Parse(json);

JsonAssert.For(document.RootElement)
    .HasString("status", "ready")
    .HasInt32("attempt", 2)
    .HasProperty("items", 0, item =>
        item.HasString("name", "first"));
```

The fluent assertion rejects duplicate object property names and reports the containing object path.

For a small reusable structure assertion, build an in-memory schema:

```csharp
JsonSchemaNode schema = JsonSchemaNode.Object(root => root
    .Required("status", JsonSchemaNode.Value(JsonSchemaType.String))
    .RequiredArrayOfObject("items", item => item
        .Required("name", JsonSchemaNode.Value(JsonSchemaType.String))),
    allowAdditionalProperties: false);

JsonAssert.For(document.RootElement)
    .MatchesSchema(schema, "result document");
```

This model is an assertion helper, not an implementation or parser of the JSON Schema specification.

## Golden JSON

```csharp
GoldenJsonAssert.EqualFile(expectedJsonPath, actualJson);
```

Golden comparison first validates both inputs as JSON and then compares their text ordinally. Whitespace, property order, and line endings are part of the contract. Golden files must be valid UTF-8 without a byte-order mark, and callers provide their path explicitly.

## Repository and Support

Source, issues, and support are available in the [MackySoft .NET Foundations repository](https://github.com/mackysoft/dotnet-foundations).

## License

This package is under the [MIT License](https://github.com/mackysoft/dotnet-foundations/blob/master/LICENSE).
