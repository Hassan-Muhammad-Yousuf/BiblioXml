# XPath Notes — Phase 7

## Step 1: XPath Paper Lab

| # | XPath expression | Prediction | Correct result | Wrong? Why? |
|---|---|---|---|---|
| 1 | `/cupboard/plate` | A, B, C | A, B, C | No |
| 2 | `//plate` | A, B, C, D | A, B, C, D | No |
| 3 | `count(/cupboard/plate)` / `count(//plate)` | 3 / 4 | 3 / 4 | No |
| 4 | `//plate[@price="18.00"]` | B, C | B, C | No |
| 5 | `//plate[1]` | A | A, D | Yes — first plate under each parent. |
| 6 | `(//plate)[1]` | A | A | No |
| 7 | `//plate[last()]` | C | C, D | Yes — last plate under each parent. |
| 8 | `/cupboard/*/plate` | D | D | No |
| 9 | `//plate[@price > 10]` | A, B, C | A, B, C | No |
| 10 | `sum(//plate/@price)` | 49 | 49 | No |
| 11 | `//plate[plate]` | C | C | No |
| 12 | `/cupboard/plate[2]/following-sibling::plate` | C | C | No |
| 13 | `count(//plate \| //cupboard)` | 5 | 5 | No |
| 14a | `//plate[@price="18.00"][1]` | B | B | No |
| 14b | `//plate[1][@price="18.00"]` | Empty | Empty | No |
| 15 | `(//plate)[last()]` | C | D | Yes — selects the last plate in the complete result set. |
| 16 | `//plate[position() > 1]` | B, C, D | B, C, D | No |
| 17 | `//plate[@price][2]` | B | B | No |

**Note:** The original Step 1 predictions were not preserved as a separate contemporaneous record. The original results were verified during the lab; rows 15–17 were added during review.

## Step 6: Experiments

Tested using `examples/xpath/sample-library.xml`.

| Experiment | Exact result | Lesson |
|---|---|---|
| E1: `//book` | `0 node(s).` | Unprefixed names do not match default namespaces. |
| E1: `//lib:book` | `3 node(s)` | Use a registered namespace prefix. |
| E2: `//*[local-name()='book']/dc:title` | 3 titles | `local-name()` ignores namespace identity. |
| E3: `count(//x:book)` | `Number: 3` | Prefixes are aliases for namespace URIs. |
| E4: `id('b1')` | `0 node(s).` | Ordinary `id` attributes are not XML IDs. |
| E5: `lower-case()`, `matches()`, `string-join()` | Unknown-function error | .NET evaluator supports XPath 1.0, not these XPath 2.0 functions. |
| E6: Single-quoted apostrophe | Invalid XPath | Apostrophes break single-quoted literals. |
| E6: Double-quoted apostrophe | `1 node(s): Stories by O'Brien` | Double quotes solve this case. |
| E7: `dc:creator != "Brian O'Nolan"` | 3 titles | At least one creator differs. |
| E7: `not(dc:creator = "Brian O'Nolan")` | 2 titles | No creator matches. |
| E8: `[year < 2000][1]` | `b2` | Filter first, then select first. |
| E8: `[1][year < 2000]` | `0 node(s).` | Select first, then filter. |
| E8: `(//lib:book[year < 2000])[1]` | `b2` | Parentheses change predicate context. |
| E9: `[lib:cites]` | `b1`, `b3` | Tests citation element existence. |
| E9: `[lib:cites/@ref]` | `b1`, `b3` | Tests reference attribute existence. |

### Additional E9 demonstration

The original library data does not demonstrate a difference because every citation has a `ref` attribute. A minimal XML example makes the distinction clear:

```xml
<a>
  <c/>
</a>
```

| XPath | Result |
|---|---|
| `a[c]` | True |
| `a[c/@r]` | False |

The first expression checks whether child element `c` exists. The second checks whether that child has attribute `r`.

### XPath 1.0 equivalents for E5

| XPath 2.0 | XPath 1.0 equivalent |
|---|---|
| `lower-case('ABC')` | `translate('ABC','ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')` |
| `matches()` | No direct equivalent |
| `string-join()` | No direct equivalent; use application code |

## Rules I Got Wrong at First

- Default namespaces require registered XPath prefixes.
- Namespace prefixes are aliases; URIs establish identity.
- `id()` requires an XML ID declaration.
- XPath string literals cannot escape matching quotes by doubling them.
- `!=` and `not(=)` have different existential behavior.
- Predicate order changes results.
- Element existence and attribute existence are different tests.
- `//plate[1]` and `(//plate)[1]` have different positional contexts.

## XPath 1.0 vs 2.0 vs .NET

XPath 1.0 provides the selection and filtering features used by BiblioXml. XPath 2.0 adds functions such as `lower-case()`, `matches()` and `string-join()`. The .NET `System.Xml.XPath` evaluator used here supports XPath 1.0, so those XPath 2.0 functions are unavailable.