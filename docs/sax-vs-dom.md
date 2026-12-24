# SAX vs DOM

## Three XML Processing Models

- **Push (SAX-style):** The parser reads XML and sends events to a handler. Our implementation uses `XmlReader` with `ISaxHandler`.
- **Pull:** The application requests the next XML node using `Read()`. The .NET type is `XmlReader`.
- **Tree (DOM):** The entire document is loaded into a navigable tree. The .NET type is `XmlDocument`.

## Models Used by Our Commands

| Command | Model | Reason |
|---|---|---|
| `stats` | Push | Processes XML through events without building a DOM tree. |
| `add-book` | DOM | Needs to modify the document by adding a book. |
| `check-rules` | DOM | Needs to look up publication IDs and years when checking citations. |

## Benchmark Results

Measurements from the generated XML libraries:

| Books | File size | SAX ms | SAX MB | DOM ms | DOM MB |
|---:|---:|---:|---:|---:|---:|
| 10,000 | TBD | TBD | TBD | TBD | TBD |
| 100,000 | 15.2 MB | 575 | -0.01 | 374 | 146.32 |
| 300,000 | TBD | TBD | TBD | TBD | TBD |

The benchmark measures retained managed memory after garbage collection, not peak memory. The slightly negative SAX result is measurement noise.

## When Is Streaming Better?

The general recommendation is to prefer DOM in ordinary XML applications because it makes navigation and editing easier.

Our measurements show an exception: DOM was faster for 100,000 books, but retained 146.32 MB, while SAX retained almost nothing.

Streaming is preferable when documents are very large, memory is limited, and processing can be performed sequentially.

## Design Limitations

- `check-rules` could use SAX in two passes: first collect publication IDs and years, then check ISBNs and citations. This saves DOM memory but requires parsing the file twice and retaining a lookup dictionary.
- `SaxStyleParser` accepts a `TextReader`, allowing files to be read incrementally without loading the entire XML into a string.
- Although `SaxStyleParser` supports incremental reading through `TextReader`, the CLI currently reads the entire XML file into a string before running its common well-formedness check. Therefore, the `stats` command is event-driven but is not fully streaming end to end.
- `LibraryEditor` accepts a string and creates an `XmlDocument`. For huge files, the original string, DOM tree, and serialized output can consume substantial memory.