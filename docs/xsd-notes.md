### Final Phase 5 Verification

All eleven invalid fixtures were tested against both validators. BiblioXml rejected all eleven; `xmllint` rejected ten and accepted `dangling-citation.xml`.

The complete test suite covers:
- Valid and invalid XSD fixtures through data-driven tests.
- Six `xsi:type` lab instances.
- Cross-phase Dublin Core title extraction from a mixed-publication document.

All 71 automated tests pass.

## Step 6 — `xsi:type` Lab

The experiment uses a separate schema in `examples/xsi-type/`. It is intentionally independent of the main BiblioXML publication model.

`ReferenceType` defines a title. `WebReferenceType` extends it with a URL, while `UnrelatedType` has a similar structure but does not inherit from `ReferenceType`.

| Instance | Expected | Observed |
|---|---|---|
| `plain.xml` | Valid | Valid |
| `subtype.xml` | Valid | Valid |
| `missing-xsi-type.xml` | Invalid | Invalid |
| `incomplete-subtype.xml` | Invalid | Invalid |
| `unrelated-type.xml` | Invalid | Invalid |
| `subtype-prefixed.xml` | Valid | Valid |

### QName namespace pitfall

The prefixed experiment initially failed because the `xsi:type` value used a namespace prefix while the element names were still unprefixed.

After qualifying the elements with the `lab` prefix, the document validated successfully.

### Validator disagreement
Explain that the XSD specification requires IDREF references to resolve, and that your .NET validator enforces this. Your installed xmllint/libxml2 accepted the dangling reference in your experiment, despite rejecting duplicate IDs.

Phrase this as an observed difference in your tested versions, not as a claim that every libxml2 version behaves identically.

The lesson: never rely on a single validator for conformance testing.

**Learning:** XML element names and `xsi:type` values are QNames. Their prefixes must resolve to the namespaces containing the corresponding schema declarations. Prefix spelling itself is not significant; namespace resolution is.

## XML Round-trip Observation

The `git diff` experiment showed that loading and serializing XML can change its formatting, indentation, whitespace, and namespace declaration placement.

These textual differences do not necessarily mean the XML structure or meaning has changed. Therefore, XML tests should check document structure and validity rather than requiring identical serialized text.