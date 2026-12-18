# BiblioXml

BiblioXml is a .NET 10 application for checking the well-formedness of XML documents and inspecting XML namespaces. It provides a reusable Core library, a command-line interface (CLI), and automated unit tests.

## Project Structure

```text
BiblioXml/
├── data/
│   ├── library.xml
│   ├── broken-case-mismatch.xml
│   ├── broken-mismatched-tags.xml
│   ├── broken-multiple-roots.xml
│   ├── broken-unescaped-ampersand.xml
│   └── broken-unquoted-attribute.xml
├── src/
│   ├── BiblioXml.Cli/
│   └── BiblioXml.Core/
├── tests/
│   └── BiblioXml.Tests/
├── BiblioXml.slnx
└── README.md
```

## Features

- Checks whether XML documents are well-formed.
- Reports XML parsing errors with line and position information.
- Inspects XML elements and reports their prefixes, local names, namespace URIs, and depth.
- Extracts Dublin Core titles from XML documents.
- Validates XML well-formedness before running namespace inspection or title extraction.

### XML Namespaces

XML namespaces distinguish elements by their namespace URI and local name, rather than by their prefixes. This allows different prefixes to identify the same namespace while keeping elements from different namespaces distinct.

## CLI Usage

Run commands from the solution root directory.

### 1. Check XML well-formedness

```bash
dotnet run --project src/BiblioXml.Cli -- check data/library.xml
```

### 2. Inspect XML namespaces

```bash
dotnet run --project src/BiblioXml.Cli -- namespaces data/library.xml
```

This command displays each element's local name, prefix, namespace URI, and nesting depth.

### 3. Extract Dublin Core titles

```bash
dotnet run --project src/BiblioXml.Cli -- titles data/library.xml
```

This command extracts elements named `title` in the Dublin Core namespace:

`http://purl.org/dc/elements/1.1/`

The command identifies elements by namespace URI and local name, not by prefix.

## Build and Test

Build the solution:

```bash
dotnet build
```

Run the automated tests:

```bash
dotnet test
```

## Technologies

- C#
- .NET 10
- System.Xml
- xUnit

## Known Limitations

- Dublin Core title extraction expects title elements to contain text rather than nested child elements. Titles containing nested markup may cause parsing to fail. Phase 4 schema validation is expected to prevent this structure.

## Project Status

Phase 1: Project foundations and XML well-formedness checking.

Phase 2: XML namespace inspection and Dublin Core title extraction.