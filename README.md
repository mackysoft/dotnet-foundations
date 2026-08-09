# MackySoft .NET Foundations

[![verify](https://github.com/mackysoft/dotnet-foundations/actions/workflows/verify.yaml/badge.svg)](https://github.com/mackysoft/dotnet-foundations/actions/workflows/verify.yaml) [![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

This repository owns product-independent .NET foundations shared by MackySoft products. NuGet packages are separated by responsibility, and each package family has its own version and release lifecycle. The repository itself does not have a single package version.

## Package families

| Family | Package | Version | Responsibility |
| --- | --- | --- | --- |
| `text-vocabularies` | [`MackySoft.Text.Vocabularies`](src/MackySoft.Text.Vocabularies/README.md) | `0.1.0` | Finite typed vocabularies with exact canonical text mappings. |
| `text-vocabularies` | [`MackySoft.Text.Vocabularies.Json`](src/MackySoft.Text.Vocabularies.Json/README.md) | `0.1.0` | `System.Text.Json` string value and property-name adapters. |
| `testing` | [`MackySoft.Testing.IO`](src/MackySoft.Testing.IO/README.md) | `0.1.0` | Portable temporary-directory lifetimes and relative-path helpers. |
| `testing` | [`MackySoft.Testing.Xunit`](src/MackySoft.Testing.Xunit/README.md) | `0.1.0` | xUnit assertions for filesystem and JSON test contracts. |

Packages within each family are released together at the same version. Package families have independent versions and release lifecycles.

## Text vocabulary boundary

The core package validates one-to-one mappings between a finite set of typed values and canonical texts. Resolution uses ordinal comparison. Definitions reject missing members, empty definitions, duplicate values, duplicate texts, empty or whitespace-only texts, and leading or trailing whitespace.

The JSON adapter delegates discovery and validation to the core package. It reads and writes vocabulary values as JSON strings and property names, checks JSON token kinds, and reports JSON data failures as `JsonException`.

The packages do not trim, ignore case, resolve aliases, normalize Unicode, describe values, generate JSON Schema, implement general text codecs, or canonicalize JSON documents.

## Testing packages

`MackySoft.Testing.IO` provides temporary-directory lifetimes, portable relative-path resolution, and deterministic cleanup behavior. It has no test-framework dependency.

`MackySoft.Testing.Xunit` adds filesystem assertions, focused JSON value and structure assertions, and exact golden JSON comparisons with xUnit diagnostics. Its in-memory JSON structure model does not implement the JSON Schema specification.

## Development

Run the source verification:

```bash
bash scripts/verify.sh
```

Pack and verify one package family:

```bash
bash scripts/pack-package-family.sh \
  --family text-vocabularies \
  --version 0.1.0 \
  --output artifacts/packages

bash scripts/verify-package-family.sh \
  --family text-vocabularies \
  --version 0.1.0 \
  --package-dir artifacts/packages
```

The package consumer verification restores from the generated local packages and builds a separate application. It therefore checks the NuGet dependency boundary rather than project-reference behavior.

## Release

`.github/workflows/package-publish.yaml` accepts an explicit package family and version. It validates, packs, and publishes only that family. Package publication uses NuGet Trusted Publishing and does not use a long-lived NuGet API key.

## License

This repository is licensed under the [MIT License](LICENSE).
