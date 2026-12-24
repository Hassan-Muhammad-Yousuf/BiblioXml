# BiblioXml

BiblioXml is a .NET 10 application for checking XML well-formedness, inspecting XML namespaces, extracting Dublin Core metadata, validating XML documents against DTDs and XML Schemas (XSD), querying publication data using XPath, and transforming XML into HTML using XSLT.

The solution contains a reusable Core library, a command-line interface (CLI), and automated tests.

## Project Structure

```text
BiblioXml/
├── data/
│   ├── invalid/
│   ├── invalid-xsd/
│   ├── xsd-fixtures/
│   ├── rule-fixtures/
│   ├── library.dtd
│   └── library.xml
├── schemas/
│   ├── dc.xsd
│   └── library.xsd
├── examples/
│   ├── xsi-type/
│   ├── xslt/
│   └── xpath/
│       └── sample-library.xml
├── xslt/
│   └── bibliography.xsl
├── docs/
│   ├── index.html
│   ├── bibliography.css
│   ├── sax-vs-dom.md
│   ├── xsd-notes.md
│   ├── xpath-notes.md
│   └── xpath-cookbook.md
├── src/
│   ├── BiblioXml.Cli/
│   └── BiblioXml.Core/
├── tests/
│   └── BiblioXml.Tests/
├── BiblioXml.slnx
└── README.md
```

## Features

- Checks XML well-formedness and reports parsing errors.
- Inspects XML namespaces and extracts Dublin Core titles.
- Validates XML documents against DTD and XSD schemas.
- Supports XSD data types, restrictions, inheritance, and `xsi:type`.
- Implements SAX-style, pull, and DOM processing.
- Calculates library statistics using streaming processing.
- Adds books using DOM manipulation.
- Checks ISBN-13 check digits and citation chronology.
- Generates large XML documents using `XmlWriter`.
- Benchmarks SAX-style processing against DOM.
- Evaluates XPath expressions using .NET.
- Searches publications using XPath filters.
- Transforms XML documents using XSLT 1.0.
- Supports XSLT parameters and file output.
- Generates an HTML bibliography with publication details and citation links.
- Includes XSLT examples, security tests, and automated tests.

## XML Namespaces

XML namespaces distinguish elements using namespace URIs and local names rather than their prefixes.

The Dublin Core namespace is:

```text
http://purl.org/dc/elements/1.1/
```

## DTD Validation

BiblioXml supports DTD validation using `System.Xml`.

The DTD in `data/library.dtd` defines elements, attributes, enumerations, IDs, and ID references.

The DTD is intentionally frozen at the original book-only publication model. The live `data/library.xml` uses XSD instead because it includes books, articles, and theses.

## XML Schema (XSD)

BiblioXml supports XSD validation using `System.Xml.Schema`.

The schemas are stored in `schemas/`:

- `library.xsd` defines publication structures and validation constraints.
- `dc.xsd` defines Dublin Core title and creator elements.

### Publication Type Hierarchy

```text
PublicationType (abstract)
├── BookType
├── ArticleType
└── SingleAuthorPublicationType (abstract, restriction)
    └── ThesisType
```

- **PublicationType:** Common publication fields and required ID.
- **BookType:** ISBN and citation links.
- **ArticleType:** Journal, optional DOI, and citations.
- **SingleAuthorPublicationType:** Restricts creators to exactly one.
- **ThesisType:** University and degree.

Supported thesis degrees are `bachelor`, `master`, and `doctorate`.

### XSD Constraints

The schemas include ISBN format, year ranges, language values, DOI patterns, non-empty text, degree enumerations, and ID references.

XSD validation supports XSD 1.0.

## XML Processing Models

BiblioXml demonstrates three processing approaches.

### Push Model (SAX-style)

Uses `XmlReader` and application handlers to process XML sequentially without retaining the entire document.

### Pull Model

Uses `XmlReader.Read()` to let the application control forward-only XML reading.

### Tree Model (DOM)

Uses `XmlDocument` to load and modify a complete XML document.

### Models Used by CLI Commands

| Command | Model |
|---|---|
| `stats` | Push |
| `add-book` | DOM |
| `check-rules` | DOM |
| `search` | XPath |
| `find` | XPath |
| `transform` | XSLT |

### SAX vs DOM Benchmark

The benchmark compares processing time and retained managed memory.

A confirmed measurement for 100,000 books:

| Books | File size | SAX time | SAX memory | DOM time | DOM memory |
|---:|---:|---:|---:|---:|---:|
| 100,000 | 15.2 MB | 575 ms | -0.01 MB | 374 ms | 146.32 MB |

The slightly negative SAX memory result is measurement noise caused by garbage collection. DOM was faster in this measurement but retained substantially more memory.

See `docs/sax-vs-dom.md` for details.

## Business-Rule Validation

`BusinessRuleChecker` implements application-level rules that are not conveniently expressed using XSD 1.0.

Current rules include:

- ISBN-13 check-digit validation.
- Citation chronology.

A document can be well-formed and XSD-valid but still violate business rules.

## XPath Support

BiblioXml uses the .NET `System.Xml.XPath` evaluator, which supports XPath 1.0.

The evaluator provides two built-in namespace prefixes:

| Prefix | Namespace URI |
|---|---|
| `lib` | `urn:biblioxml:library:1.0` |
| `dc` | `http://purl.org/dc/elements/1.1/` |

These prefixes are registered by the evaluator. XPath expressions must use them when selecting elements in those namespaces.

### Search Command

The `search` command evaluates an XPath expression against an XML document.

Syntax:

```bash
dotnet run --project src/BiblioXml.Cli -- search <file> "<xpath>"
```

Example:

```bash
dotnet run --project src/BiblioXml.Cli -- search examples/xpath/sample-library.xml "//lib:book/dc:title"
```

Search with a custom namespace prefix:

```bash
dotnet run --project src/BiblioXml.Cli -- search examples/xpath/sample-library.xml "count(//x:book)" --ns x=urn:biblioxml:library:1.0
```

The command displays matching nodes or scalar results such as numbers, strings, and booleans.

### Find Command

The `find` command searches publications using optional filters.

Syntax:

```bash
dotnet run --project src/BiblioXml.Cli -- find <file> [options]
```

Supported filters:

| Option | Description |
|---|---|
| `--type` | Publication type: book, article, or thesis |
| `--author` | Filter by creator |
| `--title` | Filter by title |
| `--year-from` | Minimum publication year |
| `--year-to` | Maximum publication year |
| `--cites` | Filter by cited publication ID |

Examples:

Search for books:

```bash
dotnet run --project src/BiblioXml.Cli -- find examples/xpath/sample-library.xml --type book
```

Search by author:

```bash
dotnet run --project src/BiblioXml.Cli -- find examples/xpath/sample-library.xml --author "O'Brien"
```

Combine filters:

```bash
dotnet run --project src/BiblioXml.Cli -- find examples/xpath/sample-library.xml --year-from 1990 --cites a1
```

The command builds XPath expressions safely and returns publication IDs, types, years, and titles.

### XPath Documentation

- `docs/xpath-notes.md` contains XPath experiments, results, and lessons.
- `docs/xpath-cookbook.md` contains 22 practical XPath queries and examples.

## XSLT Transformation

BiblioXml supports XSLT 1.0 transformations using .NET's `XslCompiledTransform`.

The `XsltTransformer` class provides:

- XML-to-HTML transformation.
- XSLT parameters.
- UTF-8 output without a byte-order mark.
- Secure stylesheet loading with external document access and script execution disabled.

### Transform Command

Syntax:

```bash
dotnet run --project src/BiblioXml.Cli -- transform <xml-file> <stylesheet-file> [--param name=value ...] [--out <file>]
```

Transform an XML document:

```bash
dotnet run --project src/BiblioXml.Cli -- transform data/library.xml xslt/bibliography.xsl
```

Pass an XSLT parameter:

```bash
dotnet run --project src/BiblioXml.Cli -- transform data/library.xml xslt/bibliography.xsl --param sortBy=year
```

Set a custom page title:

```bash
dotnet run --project src/BiblioXml.Cli -- transform data/library.xml xslt/bibliography.xsl --param pageTitle="My Research Library"
```

Write the result to a file:

```bash
dotnet run --project src/BiblioXml.Cli -- transform data/library.xml xslt/bibliography.xsl --out docs/index.html
```

### HTML Bibliography

The stylesheet `xslt/bibliography.xsl` generates an HTML bibliography containing:

- Publication counts by type.
- Books, articles, and theses.
- Publication titles, creators, and years.
- ISBN and journal information.
- DOI links.
- Internal citation links to other publications.
- Sorting by title or publication year.

The generated page is stored in `docs/index.html` and styled by `docs/bibliography.css`.

Regenerate the committed HTML page with:

```bash
dotnet run --project src/BiblioXml.Cli -- transform data/library.xml xslt/bibliography.xsl --out docs/index.html
```

The freshness test verifies that the committed HTML matches a fresh transformation of `data/library.xml`.

### XSLT Examples and Documentation

- `examples/xslt/` contains XML inputs and example stylesheets.
- `docs/xslt-notes.md` documents the XSLT experiments and their results.
- `xslt/bibliography.xsl` generates the HTML bibliography.

## CLI Usage

Run commands from the solution root directory.

### Check XML well-formedness

```bash
dotnet run --project src/BiblioXml.Cli -- check data/library.xml
```

### Inspect namespaces

```bash
dotnet run --project src/BiblioXml.Cli -- namespaces data/library.xml
```

### Extract Dublin Core titles

```bash
dotnet run --project src/BiblioXml.Cli -- titles data/library.xml
```

### Validate against a DTD

```bash
dotnet run --project src/BiblioXml.Cli -- validate-dtd data/library.xml
```

### Validate against XSD

```bash
dotnet run --project src/BiblioXml.Cli -- validate-xsd data/library.xml schemas/library.xsd schemas/dc.xsd
```

### Display statistics

```bash
dotnet run --project src/BiblioXml.Cli -- stats data/library.xml
```

### Add a book

The `add-book` command adds a book using DOM manipulation and validates the updated document against XSD schemas.

### Check business rules

```bash
dotnet run --project src/BiblioXml.Cli -- check-rules data/library.xml
```

### Generate a library

```bash
dotnet run --project src/BiblioXml.Cli -- generate 10000 /tmp/library-10k.xml
```

### Benchmark XML processing

```bash
dotnet run --project src/BiblioXml.Cli -- benchmark /tmp/library-10k.xml
```

## Exit Codes

| Exit code | Meaning |
|---|---|
| `0` | Command completed successfully. |
| `1` | Usage error, invalid document, or file error. |
| `2` | Broken schema or invalid XPath query. |

## Validation Layers

BiblioXml separates validation into three layers:

1. **Well-formedness:** Checks XML syntax and structure.
2. **Structural validation:** Checks document structure using DTD or XSD.
3. **Business-rule validation:** Checks application-specific rules such as ISBN checksums and citation chronology.

## Build and Test

Restore dependencies:

```bash
dotnet restore
```

Build:

```bash
dotnet build
```

Run tests:

```bash
dotnet test
```

The test suite covers XML parsing, namespaces, DTD, XSD, XPath, SAX-style processing, DOM editing, business rules, XML generation, XSLT transformations, and XSLT security.

## Technologies

- C#
- .NET 10
- System.Xml
- System.Xml.Schema
- XPath 1.0
- XSLT 1.0
- XslCompiledTransform
- XmlReader and XmlWriter
- XmlDocument (DOM)
- xUnit

## Known Limitations

- XPath evaluation uses XPath 1.0, not XPath 2.0.
- XSLT transformations use XSLT 1.0.
- DTD validation is not namespace-aware.
- The DTD supports only the original book-only model.
- XSD validation supports XSD 1.0.
- XSD ISBN validation checks format, while the business-rule checker verifies the check digit.
- DOI validation uses a simplified pattern.
- `LibraryEditor` loads XML into a DOM tree and is not intended for extremely large documents.
- The benchmark measures retained managed memory rather than peak memory.

## Project Status

**Phase 1 — XML Foundations:** Project setup and XML well-formedness checking.

**Phase 2 — XML Namespaces:** Namespace inspection and Dublin Core extraction.

**Phase 3 — DTD Validation:** DTD validation and ID/IDREF constraints.

**Phase 4 — XSD Validation:** XML Schema validation and data type restrictions.

**Phase 5 — XSD Inheritance:** Abstract publication types, inheritance, restrictions, and `xsi:type`.

**Phase 6 — XML Processing:** SAX-style parsing, DOM editing, statistics, business rules, generation, and benchmarking.

**Phase 7 — XPath:** XPath evaluation, CLI search, publication filtering, XPath cookbook, and XPath experiments.

**Phase 8 — XSLT:** XML-to-HTML transformation, XSLT parameters, security tests, bibliography generation, CSS styling, and committed HTML output.