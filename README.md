# BiblioXml

BiblioXml is a .NET 10 application for checking XML well-formedness, inspecting XML namespaces, extracting Dublin Core metadata, and validating XML documents against DTDs. It provides a reusable Core library, a command-line interface (CLI), and automated unit tests.

## Project Structure

```text
BiblioXml/
├── data/
│   ├── invalid/
│   │   ├── bad-language.xml
│   │   ├── dangling-reference.xml
│   │   ├── duplicate-id.xml
│   │   ├── missing-id.xml
│   │   ├── other-prefix.xml
│   │   ├── undeclared-element.xml
│   │   └── wrong-order.xml
│   ├── library.dtd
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
- Validates XML documents against DTD declarations.
- Checks DTD constraints such as element content models, required attributes, enumerated attribute values, unique IDs, and ID references.
- Provides separate well-formedness checking and DTD validation.
- Includes valid and invalid XML fixtures for testing.

### XML Namespaces

XML namespaces distinguish elements by their namespace URI and local name, rather than by their prefixes. This allows different prefixes to identify the same namespace while keeping elements from different namespaces distinct.

### Document Type Definitions (DTD)

BiblioXml supports DTD validation using `System.Xml`.

The library DTD defines the permitted document structure and constraints, including:

- Required and optional elements.
- Element ordering and occurrence requirements.
- Required attributes.
- Enumerated attribute values.
- Unique identifiers using `ID`.
- References to identifiers using `IDREF`.

The DTD is stored in `data/library.dtd` and referenced by `data/library.xml`.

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

### 4. Validate XML against a DTD

```bash
dotnet run --project src/BiblioXml.Cli -- validate-dtd data/library.xml
```

This command validates the XML document against its referenced DTD. It reports validation errors with line and position information when the document violates the DTD.

## Build and Test

Restore dependencies:

```bash
dotnet restore
```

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
- DTD validation is not namespace-aware. DTD element declarations match literal qualified names, so changing an element prefix can cause validation to fail even when the namespace URI remains the same.
- DTDs cannot enforce application-specific data types or formats, such as requiring a year to be numeric or validating an ISBN format. Phase 4 will introduce namespace-aware XSD validation.

## Project Status

**Phase 1:** Project foundations and XML well-formedness checking.

**Phase 2:** XML namespace inspection and Dublin Core title extraction.

**Phase 3:** DTD validation, including element structure, attributes, IDs, and ID references.

**Phase 4:** XML Schema (XSD) validation — planned.