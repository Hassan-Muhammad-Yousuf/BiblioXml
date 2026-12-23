# BiblioXml

BiblioXml is a .NET 10 application for checking XML well-formedness, inspecting XML namespaces, extracting Dublin Core metadata, and validating XML documents against DTDs and XML Schemas (XSD).

The solution contains a reusable Core library, a command-line interface (CLI), and automated tests.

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
├── examples/
│   └── xsi-type/
│       ├── substitution.xsd
│       ├── plain.xml
│       ├── subtype.xml
│       ├── subtype-prefixed.xml
│       ├── missing-xsi-type.xml
│       ├── incomplete-subtype.xml
│       └── unrelated-type.xml
├── src/
│   ├── BiblioXml.Cli/
│   └── BiblioXml.Core/
├── tests/
│   └── BiblioXml.Tests/
├── BiblioXml.slnx
└── README.md
```

### Test and example data

- `data/invalid/` contains malformed XML and DTD validation examples.
- `data/invalid-xsd/` contains examples that violate XSD constraints.
- `data/xsd-fixtures/valid/` contains valid publication documents.
- `data/xsd-fixtures/invalid/` contains documents designed to violate specific schema rules.
- `examples/xsi-type/` contains a separate experiment demonstrating XSD type extension and `xsi:type` validation.

## Features

- Checks whether XML documents are well-formed.
- Reports XML parsing errors with line and position information.
- Inspects XML elements and reports prefixes, local names, namespace URIs, and nesting depth.
- Extracts Dublin Core titles.
- Validates XML documents against DTD declarations.
- Validates XML documents against XSD schemas.
- Checks element content models, required attributes, enumerations, IDs, and ID references.
- Supports namespace-aware validation.
- Supports XSD data types, patterns, numeric ranges, and value restrictions.
- Supports abstract complex types, type extension, and type restriction.
- Includes valid and invalid XML fixtures for automated testing.

## XML Namespaces

XML namespaces distinguish elements using their namespace URI and local name rather than their prefixes.

Different prefixes can identify the same namespace. BiblioXml's namespace inspection and Dublin Core extraction use namespace URIs rather than relying on a particular prefix.

The Dublin Core namespace used by the project is:

```text
http://purl.org/dc/elements/1.1/
```

## Document Type Definitions (DTD)

BiblioXml supports DTD validation using `System.Xml`.

The DTD in `data/library.dtd` defines:

- Required and optional elements.
- Element ordering and occurrence requirements.
- Required attributes.
- Enumerated attribute values.
- Unique identifiers using `ID`.
- References to identifiers using `IDREF`.

### DTD Freeze Decision

The DTD is intentionally frozen at the original book-only publication model.

The live `data/library.xml` no longer contains a DOCTYPE declaration because it now includes books, articles, and theses. The existing DTD does not describe the newer publication types.

The DTD remains available for validating the original book-only fixtures. New publication types are validated using XSD instead.

## XML Schema (XSD)

BiblioXml supports XSD validation using `System.Xml.Schema`.

The schemas are stored in `schemas/`:

- `library.xsd` defines the library structure, publication types, and validation constraints.
- `dc.xsd` defines Dublin Core title and creator elements.

The schemas support namespace-qualified elements, data types, value restrictions, patterns, identifiers, and reusable type definitions.

### Publication Type Hierarchy

The library schema uses an abstract `PublicationType` as the common base for publication models.

```text
PublicationType (abstract)
├── BookType
├── ArticleType
└── SingleAuthorPublicationType (abstract, restriction)
    └── ThesisType
```

**PublicationType**

- Abstract base type.
- Defines common title, creator, and year elements.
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

The permitted degree values are:

- `bachelor`
- `master`
- `doctorate`

### XSD Constraints

The schema includes several custom types and restrictions:

- `IsbnType` checks the 13-digit ISBN format.
- `YearType` restricts years to the range 1450–2100.
- `LanguageType` defines permitted language values.
- `DoiType` uses a simplified DOI pattern.
- `NonEmptyTextType` prevents empty text values.
- `DegreeType` restricts thesis degree values.
- `CitationType` uses `xs:IDREF` for citation references.
- `Citations` is a reusable model group.

ISBN validation checks the digit format but does not calculate the ISBN check digit. DOI validation uses a simplified pattern and does not verify DOI registration.

### Live Library Data

The live `data/library.xml` demonstrates all three publication types:

- Books.
- A scholarly article with a DOI.
- A master's thesis by Claude E. Shannon.

The document uses XSD validation and no longer references the frozen DTD.

Citation links demonstrate IDREF validation, including references between different publication types.

### XSD Validation Fixtures and Experiments

The project includes valid and invalid fixtures to test:

- Required elements and attributes.
- Element ordering.
- Occurrence restrictions.
- ISBN and DOI patterns.
- Degree enumerations.
- Unique IDs and ID references.
- Publication inheritance and restrictions.

A separate experiment in `examples/xsi-type/` demonstrates how `xsi:type` selects a derived type.

It includes valid and invalid examples showing that the selected type must be validly derived from the element's declared type.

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

Extracts elements named `title` in the Dublin Core namespace.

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

The test suite includes:

- XML well-formedness tests.
- Namespace inspection tests.
- Dublin Core extraction tests.
- DTD validation tests.
- XSD validation tests.
- Data-driven valid and invalid fixture tests.
- `xsi:type` lab tests.
- Cross-phase integration tests.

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

**Phase 1 — XML Foundations:** Project setup and XML well-formedness checking.

**Phase 2 — XML Namespaces:** Namespace inspection and Dublin Core title extraction.

**Phase 3 — DTD Validation:** DTD validation, including element structure, attributes, IDs, and ID references.

**Phase 4 — XSD Validation:** XML Schema validation, schema imports, data type restrictions, and automated validation tests.

**Phase 5 — XSD Inheritance:** Abstract publication types, book, article, and thesis models, single-author restrictions, valid and invalid fixtures, `xsi:type` experiments, and cross-phase integration tests.