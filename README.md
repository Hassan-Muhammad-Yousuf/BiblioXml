# BiblioXml

BiblioXml is a .NET 10 application for checking XML well-formedness, inspecting XML namespaces, extracting Dublin Core metadata, and validating XML documents against DTDs and XML Schemas (XSD). It provides a reusable Core library, a command-line interface (CLI), and automated unit tests.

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
│   ├── invalid-xsd/
│   │   ├── empty-title.xml
│   │   ├── isbn-bad-format.xml
│   │   ├── year-not-a-year.xml
│   │   └── year-out-of-range.xml
│   ├── library.dtd
│   ├── library.xml
│   ├── broken-case-mismatch.xml
│   ├── broken-mismatched-tags.xml
│   ├── broken-multiple-roots.xml
│   ├── broken-unescaped-ampersand.xml
│   └── broken-unquoted-attribute.xml
├── schemas/
│   ├── dc.xsd
│   └── library.xsd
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
- Validates XML documents against XML Schema definitions (XSD).
- Checks DTD constraints such as element content models, required attributes, enumerated attribute values, unique IDs, and ID references.
- Checks XSD constraints such as namespaces, element types, value restrictions, patterns, and ID references.
- Provides separate well-formedness checking and grammar validation.
- Includes valid and invalid XML fixtures for testing.

### XML Namespaces

XML namespaces distinguish elements by their namespace URI and local name, rather than by their prefixes. Different prefixes can identify the same namespace.

### Document Type Definitions (DTD)

BiblioXml supports DTD validation using `System.Xml`.

The library DTD defines:

- Required and optional elements.
- Element ordering and occurrence requirements.
- Required attributes.
- Enumerated attribute values.
- Unique identifiers using `ID`.
- References to identifiers using `IDREF`.

The DTD is stored in `data/library.dtd` and referenced by `data/library.xml`.

### XML Schema (XSD)

BiblioXml supports XSD validation using `System.Xml.Schema`.

The schemas are stored in `schemas/`:

- `library.xsd` defines the library document structure and constraints.
- `dc.xsd` defines Dublin Core title and creator elements.

The library schema imports the Dublin Core schema and validates namespace-qualified elements, data types, value restrictions, and identifiers.
Citation links in the sample library are illustrative and demonstrate IDREF validation.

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

Displays each element's local name, prefix, namespace URI, and nesting depth.

### 3. Extract Dublin Core titles

```bash
dotnet run --project src/BiblioXml.Cli -- titles data/library.xml
```

Extracts elements named `title` in the Dublin Core namespace:

`http://purl.org/dc/elements/1.1/`

Elements are identified by namespace URI and local name, not by prefix.

### 4. Validate XML against a DTD

```bash
dotnet run --project src/BiblioXml.Cli -- validate-dtd data/library.xml
```

Validates the XML document against its referenced DTD and reports validation errors with line and position information.

### 5. Validate XML against XSD

```bash
dotnet run --project src/BiblioXml.Cli -- validate-xsd data/library.xml schemas/library.xsd schemas/dc.xsd
```

The command accepts an XML file followed by one or more XSD schema files. It compiles the supplied schemas and validates the XML document against them.

## Exit Codes

| Exit code | Meaning |
|---|---|
| `0` | Command completed successfully; document is valid where validation applies. |
| `1` | Invalid XML, validation errors, missing files, or incorrect command usage. |
| `2` | XSD schema problem, such as an invalid schema definition. |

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
- System.Xml.Schema
- xUnit

## Known Limitations

- Dublin Core title extraction expects title elements to contain text rather than nested child elements.
- DTD validation is not namespace-aware. DTD element declarations match literal qualified names, so changing an element prefix can cause validation to fail even when the namespace URI remains the same.
- XSD validation supports XSD 1.0 only.
- ISBN validation checks the 13-digit format but does not calculate or verify the ISBN check digit.
- Application-specific cross-field and business rules are not implemented in the XSD schemas. These checks belong in the application layer.

## Project Status

**Phase 1:** Project foundations and XML well-formedness checking.

**Phase 2:** XML namespace inspection and Dublin Core title extraction.

**Phase 3:** DTD validation, including element structure, attributes, IDs, and ID references.

**Phase 4:** XML Schema (XSD) validation, schema imports, data type restrictions, and automated validation tests.