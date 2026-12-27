# BiblioXml

A .NET 10 command-line application for managing and processing XML bibliographies.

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
```

## XML-to-HTML Pipeline

```text
library.xml → check → validate-xsd → check-rules → transform → docs/index.html
```

The pipeline checks XML syntax, structure, business rules, and presentation.

To regenerate the published HTML page:

```bash
dotnet run --project src/BiblioXml.Cli -- transform data/library.xml xslt/bibliography.xsl --out docs/index.html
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
│   └── xslt/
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

## License

See the repository for license information.