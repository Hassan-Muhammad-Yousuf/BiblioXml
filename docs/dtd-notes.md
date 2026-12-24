
# DTD Validation Notes

## What the DTD enforces

The library DTD defines the permitted structure of a library document.

It enforces:

- A library must contain one or more books.
- Each book must contain a title, one or more creators, a year, an ISBN, and optionally citations, in the declared order.
- Every book must have a unique ID.
- Every citation must reference an existing ID.
- The language attribute must be one of the declared values: en, de, or fr.
- Required attributes and declared element names must follow the DTD.

## What the DTD cannot enforce

DTD validation has limitations:

- It cannot enforce data types such as an integer year or a correctly formatted ISBN.
- It does not understand namespace URIs when matching element names.
- It cannot enforce application-specific rules, such as a year being within a particular range.

For example, the DTD accepts text in the year element. It cannot distinguish between `2008` and `thirty` based on numeric data type.

XML Schema (XSD), planned for Phase 4, will provide stronger data-type and namespace-aware validation.

## Namespace limitation

The DTD declares literal qualified names such as `dc:title`.

Changing the prefix to `dublin` while keeping the same namespace URI produces a different literal element name: `dublin:title`.

Although both prefixes can identify the same namespace URI, the DTD does not resolve that URI when validating element names.

Therefore, `other-prefix.xml` is well-formed XML but invalid against this DTD.
