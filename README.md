# BiblioXml

BiblioXml is a .NET 10 application for checking XML well-formedness, inspecting XML namespaces, extracting Dublin Core metadata, and validating XML documents against DTDs and XML Schemas (XSD). It provides a reusable Core library, a command-line interface (CLI), and automated unit tests.

## Project Structure

```text
BiblioXml/
├── data/
│   ├── invalid/
│   ├── invalid-xsd/
│   ├── xsd-fixtures/
│   │   ├── valid/
│   │   └── invalid/
│   ├── library.dtd
│   ├── library.xml
│   └── broken-*.xml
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
- Supports abstract complex types, type extension, and type restriction in XSD.
- Provides separate well-formedness checking and grammar validation.
- Includes valid and invalid XML fixtures for testing.

## XML Namespaces

XML namespaces distinguish elements by their namespace URI and local name, rather than by their prefixes. Different prefixes can identify the same namespace.

## Document Type Definitions (DTD)

BiblioXml supports DTD validation using `System.Xml`.

The library DTD defines:

- Required and optional elements.
- Element ordering and occurrence requirements.
- Required attributes.
- Enumerated attribute values.
- Unique identifiers using `ID`.
- References to identifiers using `IDREF`.

The DTD is stored in `data/library.dtd`.

### DTD Freeze Decision

The DTD is intentionally frozen at the original book-only publication model.

The live `data/library.xml` no longer contains a DOCTYPE declaration because it now includes books, articles, and theses. The existing DTD cannot describe the new publication types.

The DTD remains unchanged and is retained for validating the original book-only XML fixtures. New publication types are validated using XSD instead.

## XML Schema (XSD)

BiblioXml supports XSD validation using `System.Xml.Schema`.

The schemas are stored in `schemas/`:

- `library.xsd` defines the library document structure and constraints.
- `dc.xsd` defines Dublin Core title and creator elements.

The library schema validates namespace-qualified elements, data types, value restrictions, patterns, and identifiers.

### Publication Type Hierarchy

The library schema uses an abstract `PublicationType` as the base for publication models.

The hierarchy is:

```text
PublicationType (abstract)
├── BookType
├── ArticleType
└── SingleAuthorPublicationType (abstract, restriction)
    └── ThesisType
```

The publication types have the following characteristics:

**PublicationType**
- Abstract base type.
- Defines the common title, creator, and year elements.
- Requires a unique publication ID.
- Provides an optional language attribute with a default value of `en`.

**BookType**
- Extends `PublicationType`.
- Requires an ISBN.
- Supports zero or more citation links.

**ArticleType**
- Extends `PublicationType`.
- Requires a journal.
- Supports an optional DOI.
- Supports zero or more citation links.

**SingleAuthorPublicationType**
- Abstract restricted type derived from `PublicationType`.
- Restricts the creator element to exactly one occurrence.

**ThesisType**
- Extends `SingleAuthorPublicationType`.
- Requires a university and degree.
- Supports zero or more citation links.

The degree is restricted to the following values:

- `bachelor`
- `master`
- `doctorate`

The DOI is checked against a simplified pattern. ISBN validation checks the 13-digit format but does not calculate the ISBN check digit.

### Live Library Data

The live `data/library.xml` demonstrates all three publication types:

- Books.
- A scholarly article with a DOI.
- A master's thesis by Claude E. Shannon.

The document uses XSD validation and no longer references the frozen DTD.

Citation links in the sample library are illustrative and demonstrate IDREF validation, including references between different publication types.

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

Title extraction works across books, articles, and theses because all three publication types use Dublin Core title elements.

### 4. Validate XML against a DTD

```bash
dotnet run --project src/BiblioXml.Cli -- validate-dtd data/library.xml
```

Validates the XML document against its referenced DTD and reports validation errors with line and position information.

The live `data/library.xml` does not contain a DOCTYPE declaration, so this command reports `No DTD found`. The DTD remains available for the original book-only fixtures.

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
- The DTD describes only the original book-only model and is intentionally frozen.
- XSD validation supports XSD 1.0 only.
- ISBN validation checks the 13-digit format but does not calculate or verify the ISBN check digit.
- DOI validation uses a simplified pattern and does not verify DOI registration or resolution.
- Application-specific cross-field and business rules are not implemented in the XSD schemas. These checks belong in the application layer.

## Project Status

**Phase 1:** Project foundations and XML well-formedness checking.

**Phase 2:** XML namespace inspection and Dublin Core title extraction.

**Phase 3:** DTD validation, including element structure, attributes, IDs, and ID references.

**Phase 4:** XML Schema (XSD) validation, schema imports, data type restrictions, and automated validation tests.

**Phase 5:** XSD type inheritance and publication hierarchy, including abstract publication types, book, article, and thesis models, single-author restrictions, and expanded validation fixtures.