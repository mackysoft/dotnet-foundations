# MackySoft.Testing.IO

[![NuGet](https://img.shields.io/nuget/v/MackySoft.Testing.IO?label=MackySoft.Testing.IO)](https://www.nuget.org/packages/MackySoft.Testing.IO) [![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/mackysoft/dotnet-foundations/blob/master/LICENSE)

`MackySoft.Testing.IO` provides portable temporary-directory lifetimes and path helpers for deterministic .NET tests without depending on a test framework.

The package targets `net8.0`. It creates temporary directory scopes, validates portable relative paths, and provides explicit cleanup modes.

## Installation

Install a pinned version from nuget.org:

```bash
dotnet add package MackySoft.Testing.IO --version <version>
```

## Temporary Directories

```csharp
using MackySoft.Testing.IO;

using TestDirectoryScope scope = TestDirectories.CreateTempScope(
    areaName: "configuration-tests",
    testCaseName: "writes-json");

string inputPath = scope.WriteFile(
    "input/settings.json",
    "{\"enabled\":true}");

string outputDirectory = scope.CreateDirectory("output");
```

Names passed to `CreateTempScope` must be portable single path segments. A segment cannot contain Windows-reserved or control characters, end with whitespace or a period, or use a Windows reserved device name. Paths resolved by a scope may use `/` or `\` separators on every supported operating system, but must remain relative and must not contain empty, `.` or `..` segments.

The root scope deletes its directory when disposed. `DirectoryCleanupMode.Strict` reports an `IOException` if cleanup fails; `DirectoryCleanupMode.BestEffort` suppresses expected filesystem cleanup failures after attempting deletion. Call `Preserve()` when retaining the directory is an explicit part of test diagnostics.

## Repository and Support

Source, issues, and support are available in the [MackySoft .NET Foundations repository](https://github.com/mackysoft/dotnet-foundations).

## License

This package is under the [MIT License](https://github.com/mackysoft/dotnet-foundations/blob/master/LICENSE).
