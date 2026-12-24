# DTD vs XSD

## 1. Purpose and scope

This document compares DTD and XSD based on the experiments conducted in BiblioXML Phases 3–5. It summarizes their validation capabilities and explains why XSD was selected for the evolving publication model.

## 2. Side-by-side comparison

| Aspect | DTD | XSD | Evidence |
|---|---|---|---|
| Syntax | Non-XML syntax | XML-based syntax | `data/library.dtd`, `schemas/library.xsd` |
| Data types | Limited | Rich built-in and custom types | `schemas/library.xsd` |
| Namespaces | No native namespace awareness | Namespace-aware | `data/invalid/other-prefix.xml`, `schemas/dc.xsd` |
| Reuse | Parameter entities | Groups and named types | `schemas/library.xsd` |
| Inheritance | Not supported | Extension and restriction | `schemas/library.xsd` |
| Occurrence control | `?`, `*`, `+` | `minOccurs`, `maxOccurs` | `data/library.dtd`, `schemas/library.xsd` |
| Attribute defaults | Supported | Supported | `data/library.dtd`, `schemas/library.xsd` |
| ID/IDREF | Supported | Supported | `data/library.dtd`, `schemas/library.xsd`, `data/xsd-fixtures/invalid/dangling-citation.xml` |
| Entities | General and parameter entities | No equivalent general-entity declarations | Theory only; not demonstrated by the current `data/library.dtd` |
| Patterns and ranges | Not supported for element text | Supported | `data/invalid-xsd/isbn-bad-format.xml`, `data/invalid-xsd/year-out-of-range.xml`, `schemas/library.xsd` |
| Security | External entity risks | External resource risks | `src/BiblioXml.Core/XmlReaderFactory.cs` |
| Tool support | `xmllint`, .NET XML APIs | `xmllint`, .NET XML APIs | `src/BiblioXml.Core/` and `data/xsd-fixtures/invalid/dangling-citation.xml` |

### Validator behavior: IDREF discrepancy

The XML Schema specification requires an `xs:IDREF` value to reference an existing `xs:ID` value in the document. The .NET XSD validator used by BiblioXML enforces this requirement.

During testing, the installed `xmllint`/libxml2 version accepted `data/xsd-fixtures/invalid/dangling-citation.xml`, even though the document contains a citation referencing an undeclared ID. BiblioXML's .NET validator correctly rejected the same fixture with an undeclared-ID error.

This is an observed difference between the tested validator implementations. It should not be interpreted as evidence that the XSD specification permits unresolved IDREF values or that every libxml2 version behaves identically.

**Lesson:** Do not rely on a single validator when checking XML schema behavior. Compare results with the specification and, where practical, test with more than one implementation.

## 3. BiblioXML rule comparison

| Rule | DTD | XSD |
|---|:---:|:---:|
| Required id | ✅ | ✅ |
| Unique id | ✅ | ✅ |
| IDREF citations | ✅ | ✅ |
| Language enumeration | ✅ | ✅ |
| Element order | ✅ | ✅ |
| Numeric year | ❌ | ✅ |
| Year range | ❌ | ✅ |
| ISBN pattern | ❌ | ✅ |
| Non-empty title | ❌ | ✅ |
| Prefix independence | ❌ | ✅ |
| Shared publication fields | ❌ | ✅ |
| Thesis exactly one author | ✅ | ✅ |
| DOI pattern | ❌ | ✅ |
| Degree enumeration | ❌ | ✅ |
| `xsi:type` substitution | ❌ | ✅ |

Evidence: `data/library.dtd`, `schemas/library.xsd`, `schemas/dc.xsd`, `data/invalid-xsd/`, `data/xsd-fixtures/`, and `examples/xsi-type/`.

## 4. When DTD is still reasonable

DTD remains useful for legacy XML documents, small formats requiring basic structural validation, and documents that depend on general entity declarations. It is simpler than XSD when advanced data constraints are unnecessary.

## 5. Decision record: Why BiblioXML uses XSD

BiblioXML uses XSD because it needs stronger data validation than DTD provides. XSD supports namespaces, data types, patterns, numeric ranges, and enumerations. Type inheritance allows books, articles, and theses to share common fields while retaining specialized rules. The `xsi:type` experiment demonstrates additional type-selection capabilities.

**DTD validation is frozen at the Phase 3 book-only model.** XSD is the validation mechanism for the expanded publication model.