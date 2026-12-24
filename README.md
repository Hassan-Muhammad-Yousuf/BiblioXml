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
│   ├── rule-fixtures/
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
├── docs/
│   ├── sax-vs-dom.md
│   └── xsd-notes.md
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
- `data/rule-fixtures/` contains documents designed to test application-level business rules.
- `examples/xsi-type/` contains a separate experiment demonstrating XSD type extension and `xsi:type` validation.
- `docs/` contains project notes and XML processing comparisons.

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
- Provides push-style XML processing using `XmlReader`.
- Calculates library statistics using streaming processing.
- Adds books using DOM manipulation and XML serialization.
- Checks ISBN-13 check digits and citation chronology.
- Generates large XML library documents using a streaming `XmlWriter`.
- Compares SAX-style processing and DOM loading through a benchmark command.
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

## XML Processing Models

BiblioXml demonstrates three XML processing approaches.

### Push Model (SAX-style)

The parser reads XML and sends events to an application handler.

The project implements this using `SaxStyleParser`, `ISaxHandler`, and `XmlReader`.

It is suitable for sequential processing without retaining the complete XML document.

### Pull Model

The application controls reading by requesting the next XML node using `XmlReader.Read()`.

This provides forward-only reading with control over the processing loop.

### Tree Model (DOM)

The complete XML document is loaded into an object tree using `XmlDocument`.

DOM supports navigation, random access, and document modification, but requires more memory.

### Models Used by CLI Commands

| Command | Model | Reason |
|---|---|---|
| `stats` | Push | Calculates statistics while processing XML events. |
| `add-book` | DOM | Modifies the document by adding a new book. |
| `check-rules` | DOM | Looks up publication IDs and years to check citation chronology. |

### SAX vs DOM Benchmark

The project includes a streaming library generator and a benchmark command.

The benchmark compares processing time and retained managed memory for SAX-style processing and DOM loading.

A confirmed measurement for a 100,000-book document:

| Books | File size | SAX time | SAX memory | DOM time | DOM memory |
|---:|---:|---:|---:|---:|---:|
| 100,000 | 15.2 MB | 575 ms | -0.01 MB | 374 ms | 146.32 MB |

The slightly negative SAX memory result is measurement noise caused by garbage collection.

The benchmark measures retained managed memory after processing, not peak memory or total allocations.

DOM was faster in this particular measurement, but retained substantially more memory. Streaming is useful when processing large documents with limited memory and when the operation can be performed sequentially.

See [`docs/sax-vs-dom.md`](docs/sax-vs-dom.md) for the processing-model comparison and benchmark discussion.

## Business-Rule Validation

Some application rules cannot conveniently be expressed using the project's XSD 1.0 schemas.

BiblioXml implements these rules in `BusinessRuleChecker`.

Current rules include:

- **ISBN-13 check digit:** verifies the checksum using alternating weights of 1 and 3.
- **Citation chronology:** checks that a publication does not cite another publication from a later year.

The `check-rules` command performs these checks after XML parsing.

A document can be well-formed and XSD-valid but still violate business rules.

The `data/rule-fixtures/` directory contains invalid examples for testing these rules.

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

### 6. Display library statistics

```bash
dotnet run --project src/BiblioXml.Cli -- stats data/library.xml
```

Displays:

- Total publications.
- Books, articles, and theses.
- Citations.
- Distinct creators.
- Earliest and latest publication years.

Statistics are calculated using the push-style parser.

### 7. Add a book

The `add-book` command adds a new book to the library using DOM manipulation.

It accepts book details such as an ID, title, author, year, and ISBN. The updated document is validated against the XSD schemas before being written.

### 8. Check business rules

```bash
dotnet run --project src/BiblioXml.Cli -- check-rules data/library.xml
```

Checks ISBN-13 check digits and citation chronology.

### 9. Generate a library

```bash
dotnet run --project src/BiblioXml.Cli -- generate 10000 /tmp/library-10k.xml
```

Generates an XML library containing the requested number of books using a streaming `XmlWriter`.

Generated benchmark files can be stored in `/tmp` rather than committed to the repository.

### 10. Benchmark XML processing

```bash
dotnet run --project src/BiblioXml.Cli -- benchmark /tmp/library-10k.xml
```

Compares SAX-style processing and DOM loading, reporting file size, processing time, and retained managed memory.

## Exit Codes

| Exit code | Meaning |
|---|---|
| `0` | Command completed successfully; document is valid where validation applies. |
| `1` | Invalid XML, validation errors, business-rule violations, missing files, or incorrect command usage. |
| `2` | XSD schema problem, such as an invalid schema definition. |

## Validation Layers

BiblioXml separates validation into three layers.

1. **Well-formedness:** checks basic XML syntax, including element nesting and valid XML structure.
2. **Structural validation:** checks document structure using DTD or XSD rules, including required elements, attributes, data types, and references.
3. **Business-rule validation:** checks application-specific rules such as ISBN-13 check digits and citation chronology.

A document can be well-formed and XSD-valid but still violate business rules.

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
- SAX-style parser tests.
- Statistics handler tests.
- DOM editing tests.
- ISBN-13 and business-rule tests.
- XML generator tests.

## Technologies

- C#
- .NET 10
- System.Xml
- System.Xml.Schema
- XmlReader and XmlWriter
- XmlDocument (DOM)
- xUnit

## Known Limitations

- Dublin Core title extraction expects title elements to contain text rather than nested child elements.
- DTD validation is not namespace-aware. DTD element declarations match literal qualified names, so changing an element prefix can cause validation to fail even when the namespace URI remains the same.
- The DTD describes only the original book-only model and is intentionally frozen.
- XSD validation supports XSD 1.0 only.
- ISBN validation in the XSD checks the 13-digit format but does not calculate the ISBN check digit. The application-level business-rule checker performs that calculation.
- DOI validation uses a simplified pattern and does not verify DOI registration or resolution.
- Application-specific cross-field and business rules are not implemented in the XSD schemas. These checks belong in the application layer.
- `LibraryEditor` loads the XML string into a DOM tree, so it is not intended for extremely large documents.
- The benchmark measures retained managed memory rather than peak memory.

## Project Status

**Phase 1 — XML Foundations:** Project setup and XML well-formedness checking.

**Phase 2 — XML Namespaces:** Namespace inspection and Dublin Core title extraction.

**Phase 3 — DTD Validation:** DTD validation, including element structure, attributes, IDs, and ID references.

**Phase 4 — XSD Validation:** XML Schema validation, schema imports, data type restrictions, and automated validation tests.

**Phase 5 — XSD Inheritance:** Abstract publication types, book, article, and thesis models, single-author restrictions, valid and invalid fixtures, `xsi:type` experiments, and cross-phase integration tests.

**Phase 6 — XML Processing:** DOM learning tests, SAX-style parsing, streaming statistics, DOM-based editing, ISBN-13 and business-rule validation, XML generation, and SAX vs DOM benchmarking.
