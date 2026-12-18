# BiblioXml

BiblioXml is a .NET application for checking the well-formedness of XML documents. It provides a reusable Core library for XML validation, a command-line interface (CLI) for validating XML files, and a test project containing automated unit tests. The project is built using C# and .NET.

## Prerequisites

- .NET SDK 10.0 or later
- Git

## Build

Clone the repository and navigate to its root directory.

Build the solution:

```bash
dotnet build
```

## Test

Run the automated unit tests:

```bash
dotnet test
```

## Run

Validate an XML file using the CLI:

```bash
dotnet run --project src/BiblioXml.Cli -- check data/library.xml
```

To check another XML file, replace the file path:

```bash
dotnet run --project src/BiblioXml.Cli -- check data/broken.xml
```

The CLI reports whether the XML document is well-formed. If parsing fails, it displays the error message, line number and line position.

## Project Structure

```text
BiblioXml/
├── data/                   # Sample XML documents
├── src/
│   ├── BiblioXml.Core/     # XML validation logic
│   └── BiblioXml.Cli/      # Command-line application
├── tests/
│   └── BiblioXml.Tests/    # Unit tests
└── BiblioXml.slnx
```