# XSLT Lab Notes

## L1 — Anschrift

**Prediction:** Only `Vorname`, `Nachname`, `Strasse`, `PLZ`, and `Ort` will appear. Sensitive fields will be hidden.

**Actual output:**
```xml
<?xml version="1.0" encoding="utf-8"?>
<Anschrift>
  <Vorname>Peter</Vorname>
  <Nachname>Pater</Nachname>
  <Strasse>Ahorn Weg 3</Strasse>
  <PLZ>09111</PLZ>
  <Ort>Chemnitz</Ort>
</Anschrift>
```

**Lesson:** `xsl:copy-of` copies only selected nodes.

## L2 — Empty stylesheet

**Prediction:** Built-in template rules will output all text, including `pass123`.

**Actual output:**
```text
Peter
Pater
123
888
pass123
p@ter.com
09111
Ahorn Weg 3
Chemnitz
```

**Lesson:** Built-in rules recursively process document and element children and copy text and attribute values. Comments and processing instructions produce no output. An empty stylesheet is therefore not a security filter: sensitive text can leak.

## L3 — value-of and node selection

**Prediction:** `value-of select="//tier"` returns only the first animal, `Pferd`. A loop lists all five animals.

**Actual output:**
```text
First animal:
Pferd
Names: Blacky Zewa Knut Lisa BigKing
Count: 5
```

**Lesson:** `xsl:value-of` returns the string value of the first selected node. `xsl:for-each` processes every selected node; `count()` counts them.

## L4 — Sorting

**Prediction:** Text sorting gives `10, 100, 2, 9`; numeric sorting gives `2, 9, 10, 100`.

**Actual output:**
```text
Text sorting:
10 100 2 9
Numeric sorting: 2 9 10 100
```

**Lesson:** Text sorting is lexicographical. Use `data-type="number"` for numeric values.

## L5 — Zoo names

**Prediction:** Animals are sorted alphabetically. Blacky and Zewa receive `[sick bay]`.

**Actual output:**
```text
Animals: 5
BigKing (Löwe)
Blacky (Pferd) [sick bay]
Knut (Eisbär)
Lisa (Eisbär)
Zewa (Katze) [sick bay]
```

**Lesson:** `xsl:sort` orders selected nodes. `ancestor::krankenstation` identifies animals inside the sick bay.

---

## XSLT and XPath concepts

- **`apply-templates`:** Delegates selected nodes to matching templates. Used for publications in `bibliography.xsl`.
- **`for-each`:** Iterates directly over selected nodes. Used for publication creators.
- **`match`:** Defines which nodes a template handles.
- **`select`:** Defines which nodes or values an instruction processes.
- **`exclude-result-prefixes`:** Prevents unnecessary source namespace declarations in the result.
- **Attribute value templates:** Insert XPath values into attributes, e.g. `href="#{$ref}"`.

Text sorting produces `10, 100, 2, 9` because it compares characters. Numeric sorting uses `data-type="number"`.

## Transformation pipeline

1. Source XML is parsed into a source tree.
2. Templates and XPath expressions process the source.
3. Instructions construct the result tree.
4. The result tree is serialized into output.

`xsl:output` controls serialization, including method, encoding, indentation, declaration, and doctype.

## Serialization and browser compatibility

The bibliography uses `method="xml"` to produce predictable, well-formed output.

Two browser considerations:

- The HTML doctype `about:legacy-compat` and `<html lang="en">` help browsers interpret the page in standards mode.
- XML serialization can self-close empty elements. The stylesheet avoids empty non-void HTML elements, and a test checks this.

## Encoding

A `StringWriter` reports UTF-16 encoding, which can cause an XML declaration to disagree with the actual saved UTF-8 file.

BiblioXml avoids this by cloning `OutputSettings`, setting UTF-8 without a BOM, serializing through a `MemoryStream`, and decoding the bytes as UTF-8.

## Security

- `document()` can access external XML resources.
- XSLT scripts can execute code.

BiblioXml uses `XsltSettings.Default` and a null resolver when loading stylesheets. This disables document access and script execution and prevents external stylesheet resolution.

## XSLT versions

.NET's built-in `XslCompiledTransform` supports XSLT 1.0 and XPath 1.0. XSLT 2.0 adds sequences, grouping, and regular expressions. XSLT 3.0 adds features such as streaming, maps, and arrays. The built-in .NET engine does not support versions 2.0 or 3.0.

## Bibliography transformation

`xslt/bibliography.xsl` transforms `data/library.xml` into `docs/index.html`.

It supports publication counts, books, articles, theses, DOI links, citations, custom page titles, and sorting by title or year. The generated page uses `docs/bibliography.css`.

Regenerate it with:

```bash
dotnet run --project src/BiblioXml.Cli -- transform data/library.xml xslt/bibliography.xsl --out docs/index.html
```

A freshness test checks that the committed HTML matches a fresh transformation.