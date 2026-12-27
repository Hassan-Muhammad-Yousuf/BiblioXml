# Phase 9 — RDF and RDFS

## 1. Theory Summary

### RDF (Resource Description Framework)
- RDF represents information as a directed graph.
- Its basic unit is a triple: Subject, Predicate, Object.
- Subjects are IRIs or blank nodes.
- Predicates are always IRIs.
- Objects can be IRIs, blank nodes, or literals.

### IRIs and Namespaces
- URI identifies a resource.
- IRI supports international characters.
- URL identifies a resource's location.
- URN provides a location-independent name.
- Namespaces and prefixes simplify identifiers.

### Literals and Datatypes
- Literals contain lexical values and datatypes.
- Common datatypes include `xsd:string`, `xsd:integer`, `xsd:decimal`, and `xsd:boolean`.
- Language tags identify the language of text, e.g. `"Hello"@en`.

### Other RDF Concepts
- Blank nodes represent anonymous resources.
- Containers: `rdf:Bag`, `rdf:Seq`, `rdf:Alt`.
- Collections use `rdf:first`, `rdf:rest`, and `rdf:nil`.
- Reification describes an RDF statement using `rdf:Statement`.

### RDF Serialization
- Turtle: compact and readable.
- RDF/XML: XML-based representation.
- Notation3: extends Turtle with logical constructs.
- JSON-LD: represents linked data using JSON.

### RDFS (RDF Schema)
- Defines classes and properties.
- `rdfs:Class` identifies classes.
- `rdfs:subClassOf` defines class inheritance.
- `rdfs:domain` describes a property's subject class.
- `rdfs:range` describes its object class or datatype.
- `rdfs:subPropertyOf` defines property hierarchies.
- RDFS supports inference; domain and range are not validation rules.

## 2. BiblioXml Implementation

**Dependency:** `dotNetRdf.Core 3.5.2`

**Main files:**
- `Namespaces.cs` — RDF, RDFS, XSD and bibliography namespaces.
- `RdfVocabulary.cs` — publication classes and properties.
- `RdfConverter.cs` — XML-to-RDF graph conversion.
- `RdfConverterTests.cs` — RDF/RDFS and serialization tests.

### Implemented functionality
- Convert books, articles, and theses into RDF resources.
- Convert titles and creators into literals.
- Convert publication years into `xsd:integer`.
- Represent citations as resource relationships.
- Declare RDFS classes, subclasses, domains, and ranges.
- Serialize graphs as Turtle and RDF/XML.

## 3. CLI Commands

Generate Turtle:

```bash
dotnet run --project src/BiblioXml.Cli -- rdf data/library.xml --format turtle --out output/library.ttl
```

Generate RDF/XML:

```bash
dotnet run --project src/BiblioXml.Cli -- rdf data/library.xml --format rdfxml --out output/library.rdf
```

## 4. Testing

Eight RDF converter tests passed, including round-trip tests for both serialization formats.

The complete solution test suite also passed, confirming earlier phases remain functional.

## 5. Phase 9 Status

RDF/RDFS implementation, CLI integration, serialization, and automated tests completed.

Documentation and Git release steps remain.