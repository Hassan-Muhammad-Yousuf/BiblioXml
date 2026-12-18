
# BiblioXml

BiblioXml is a .NET 10 application for checking the well-formedness of XML documents. It provides a reusable Core library, a command-line interface (CLI), and automated unit tests.

## Prerequisites

- .NET SDK 10.0 or later
- Git

## Build

Clone the repository and navigate to its root directory.

```bash
dotnet build
```

## Test

Run the automated unit tests:

```bash
dotnet test
```

## Run

Validate the sample library XML document:

```bash
dotnet run --project src/BiblioXml.Cli -- check data/library.xml
```

Validate a malformed XML document:

```bash
dotnet run --project src/BiblioXml.Cli -- check data/broken-mismatched-tags.xml
```

The CLI reports whether the XML document is well-formed. If parsing fails, it displays the error message, line number, and line position.

## Sample XML Files

The `data/` directory contains one valid XML document and five intentionally malformed XML documents.

| File | Demonstrated XML error |
|---|---|
| `library.xml` | Well-formed library document |
| `broken-mismatched-tags.xml` | Incorrectly nested tags |
| `broken-unquoted-attribute.xml` | Unquoted attribute value |
| `broken-multiple-roots.xml` | Multiple root elements |
| `broken-unescaped-ampersand.xml` | Unescaped ampersand |
| `broken-case-mismatch.xml` | Case-sensitive element names |

## Project Structure

```text
BiblioXml/
├── data/                   # Sample XML documents
├── src/
│   ├── BiblioXml.Core/     # XML validation logic
│   └── BiblioXml.Cli/      # Command-line application
├── tests/
│   └── BiblioXml.Tests/    # Automated unit tests
└── BiblioXml.slnx
```

## Technologies

- C#
- .NET 10
- XML
- xUnit
