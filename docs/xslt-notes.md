# XSLT Lab Notes

## L1 — Anschrift

**Prediction:** Only `Vorname`, `Nachname`, `Strasse`, `PLZ`, and `Ort` will appear. `Tel`, `Fax`, `PW`, and `M` will be hidden. The XML declaration should specify UTF-8 encoding.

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

**Lesson:** `xsl:copy-of` copies only the selected XML nodes. This allows unwanted fields, including sensitive information, to be excluded from the output.

## L2 — Empty stylesheet

**Prediction:** Built-in XSLT template rules will output the text content of the document, including the sensitive value `pass123`.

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

**Lesson:** XSLT's built-in template rules recursively process elements and output their text nodes. An empty stylesheet does not remove sensitive information.

## L3 — value-of and node selection

**Prediction:** `value-of select="//tier"` will output only the first matching animal's text, `Pferd`. The `for-each` instruction will list all five animal names, and the count will be 5.

**Actual output:**
```text
First animal:
Pferd
Names: Blacky Zewa Knut Lisa BigKing
Count: 5
```

**Lesson:** `xsl:value-of` outputs the string value of the first node in a selected node-set. `xsl:for-each` processes every selected node, while `count()` returns the number of matching nodes.

## L4 — Sorting

**Prediction:** Text sorting will produce `10, 100, 2, 9`. Numeric sorting will produce `2, 9, 10, 100`.

**Actual output:**
```text
Text sorting:
10 100 2 9
Numeric sorting: 2 9 10 100
```

**Lesson:** `data-type="text"` sorts values lexicographically (character by character), while `data-type="number"` sorts them by numerical value.

## L5 — Zoo names

**Prediction:** Animals will be sorted alphabetically by name: BigKing, Blacky, Knut, Lisa, and Zewa. Blacky and Zewa will receive the `[sick bay]` label because they are descendants of `krankenstation`.

**Actual output:**
```text
Animals: 5
BigKing (Löwe)
Blacky (Pferd) [sick bay]
Knut (Eisbär)
Lisa (Eisbär)
Zewa (Katze) [sick bay]
```

**Lesson:** `xsl:sort` sorts the selected animals by their names. The XPath axis `ancestor::krankenstation` identifies animals located inside the sick bay, even if they are nested within other elements.