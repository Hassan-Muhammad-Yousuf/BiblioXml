# BiblioXml

A .NET 10 command-line application for managing and processing XML bibliographies, with XML validation, transformation, RDF generation, and SPARQL querying capabilities.

## Features

- XML well-formedness checking
- DTD validation
- XSD validation, including inheritance
- XPath queries and business-rule checks
- XSLT transformations
- HTML bibliography generation
- RDF graph generation from XML
- RDFS classes, subclasses, and property definitions
- RDF serialization using Turtle and RDF/XML
- SPARQL queries: SELECT, ASK, CONSTRUCT, and DESCRIBE
- SPARQL filtering, aggregation, and named graph queries
- SPARQL UPDATE operations
- Federated queries using remote SPARQL endpoints
- Remote SPARQL queries using HTTP GET and POST

## Architecture

```mermaid
flowchart TD
    A["BiblioXml Application"] --> B["CLI"]
    B --> C["Core Library"]
    C --> D["XML Processing"]
    C --> E["RDF / RDFS"]
    C --> F["SPARQL"]
    D --> G["Validation"]
    D --> H["XPath"]
    D --> I["XSLT"]
    E --> J["RDF Graph"]
    J --> K["Turtle / RDF-XML"]
    F --> L["Local Queries"]
    F --> M["SPARQL UPDATE"]
    F --> N["Remote SPARQL"]
    N --> O["HTTP GET / POST"]
    O --> P["Remote Endpoints"]
```

## XML-to-HTML Pipeline

```mermaid
flowchart LR
    A["library.xml"] --> B["Well-formedness Check"]
    B --> C["XSD Validation"]
    C --> D["Business Rules"]
    D --> E["XSLT Transformation"]
    E --> F["docs/index.html"]
```

The pipeline checks XML syntax, structure, business rules, and presentation.

To regenerate the published HTML page:

```bash
dotnet run --project src/BiblioXml.Cli -- transform data/library.xml xslt/bibliography.xsl --out docs/index.html
```

## RDF and SPARQL Workflow

```mermaid
flowchart TD
    A["library.xml"] --> B["RdfConverter"]
    B --> C["RDF Graph"]
    C --> D["RDFS Vocabulary"]
    C --> E["Turtle Serialization"]
    C --> F["RDF/XML Serialization"]
    C --> G["SPARQL Query Service"]
    G --> H["SELECT / ASK"]
    G --> I["CONSTRUCT / DESCRIBE"]
    G --> J["SPARQL UPDATE"]
    K["Remote SPARQL Service"] --> L["HTTP GET / POST"]
    L --> M["Remote SPARQL Endpoint"]
```

## Requirements

- .NET 10 SDK

## Build and Test

```bash
dotnet build
dotnet test
```

## CLI Commands

```bash
# Check XML well-formedness
dotnet run --project src/BiblioXml.Cli -- check data/library.xml

# Validate against a DTD
dotnet run --project src/BiblioXml.Cli -- validate-dtd data/library.xml

# Validate against an XSD
dotnet run --project src/BiblioXml.Cli -- validate-xsd data/library.xml

# Run business-rule checks
dotnet run --project src/BiblioXml.Cli -- check-rules data/library.xml

# Transform XML using XSLT
dotnet run --project src/BiblioXml.Cli -- transform data/library.xml xslt/bibliography.xsl --out docs/index.html

# Convert XML to RDF (Turtle)
dotnet run --project src/BiblioXml.Cli -- rdf data/library.xml --format turtle --out output/library.ttl

# Convert XML to RDF (RDF/XML)
dotnet run --project src/BiblioXml.Cli -- rdf data/library.xml --format rdfxml --out output/library.rdf

# Execute a SPARQL query
dotnet run --project src/BiblioXml.Cli -- sparql data/library.xml examples/sparql-books.rq
```

## Project Structure

```text
BiblioXml/
├── src/
│   ├── BiblioXml.Core/
│   └── BiblioXml.Cli/
├── tests/
│   └── BiblioXml.Tests/
├── data/
├── examples/
│   ├── xslt/
│   └── sparql-*.rq
├── xslt/
├── docs/
└── README.md
```

## Exit Codes

| Code | Meaning |
|---|---|
| `0` | Success |
| `1` | Invalid arguments or input |
| `2` | Validation, XPath, or XSLT processing error |

## Documentation

- [XSLT Lab Notes](docs/xslt-notes.md)
- [RDF/RDFS Notes](rdf-rdfs-notes.md)
- [Generated Bibliography](docs/index.html)
- [Bibliography Stylesheet](xslt/bibliography.xsl)

## Technologies

- C# and .NET 10
- XML, DTD, XSD, XPath, and XSLT
- RDF, RDFS, and SPARQL
- dotNetRDF 3.5.2
- xUnit

## License

See the repository for license information.