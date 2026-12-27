# Phase 10 — SPARQL

## 1. What is SPARQL?
SPARQL (SPARQL Protocol and RDF Query Language) is used to query, retrieve, filter, and modify RDF data stored as triples (Subject, Predicate, Object).

## 2. Query Structure
A SPARQL query generally contains:
- PREFIX declarations
- SELECT / ASK / CONSTRUCT / DESCRIBE
- WHERE graph patterns
- Optional modifiers

## 3. Variables and Triple Patterns
Variables use `?` or `$`. Triple patterns match RDF triples.

Shorthand:
- `;` — same subject, different predicates.
- `,` — same subject and predicate, different objects.

## 4. Query Forms
- SELECT: returns variable bindings.
- ASK: returns true or false.
- CONSTRUCT: creates an RDF graph.
- DESCRIBE: returns an RDF description.

## 5. Graph Patterns and Filters
- OPTIONAL: retrieves optional information.
- FILTER: restricts results.
- UNION: combines alternative patterns.
- FILTER NOT EXISTS: excludes matching patterns.

Common functions include `BOUND`, `STR`, `LANG`, `DATATYPE`, `REGEX` and `sameTerm`.

## 6. Values and Modifiers
- VALUES: supplies predefined values.
- BIND: creates a variable from an expression.
- DISTINCT: removes duplicates.
- ORDER BY: sorts results.
- LIMIT and OFFSET: control result quantity and position.

## 7. Aggregation and Subqueries
SPARQL supports COUNT, SUM, MIN, MAX and AVG.

- GROUP BY groups results.
- HAVING filters groups.
- Subqueries perform nested query operations.

## 8. RDF Datasets and Updates
An RDF dataset contains a default graph and optional named graphs.

- FROM / FROM NAMED: define query datasets.
- GRAPH: accesses named graphs.
- INSERT / DELETE: modify triples.
- LOAD, CLEAR, CREATE and DROP: manage graphs.

## 9. CONSTRUCT and Federated Queries
CONSTRUCT generates a new RDF graph.

SERVICE queries remote SPARQL endpoints, allowing data retrieval from external RDF sources. SERVICE SILENT allows execution to continue after remote errors.

## 10. SPARQL HTTP Protocol
Remote SPARQL endpoints communicate through HTTP:
- GET: sends queries in URL parameters.
- POST: sends queries in the request body.
- Accept: specifies the expected response format, such as SPARQL JSON or XML.

## 11. BiblioXml Implementation

Using .NET 10, C# and dotNetRDF 3.5.2, Phase 10 implemented:

- `SparqlQueryService`: local graph and dataset queries, plus SPARQL UPDATE.
- `RemoteSparqlQueryService`: remote queries using HTTP GET and POST.
- Named graph and federated query examples.
- xUnit tests for query execution, updates and remote HTTP requests.

**Learning outcome:** Ability to query, construct, update and access RDF data locally and through remote SPARQL endpoints.