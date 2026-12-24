# Phase 7 – Step 1: XPath Paper Lab

**Objective:** Predict each XPath result using `examples/xpath/cupboard.xml`, then verify with `xmllint`.

| # | XPath expression | Correct result |
|---|---|---|
| 1 | `/cupboard/plate` | A, B, C |
| 2 | `//plate` | A, B, C, D |
| 3 | `count(/cupboard/plate)` and `count(//plate)` | 3, 4 |
| 4 | `//plate[@price="18.00"]` | B, C |
| 5 | `//plate[1]` | A, D |
| 6 | `(//plate)[1]` | A |
| 7 | `//plate[last()]` | C, D |
| 8 | `/cupboard/*/plate` | D |
| 9 | `//plate[@price > 10]` | A, B, C |
| 10 | `sum(//plate/@price)` | 49 |
| 11 | `//plate[plate]` | C |
| 12 | `/cupboard/plate[2]/following-sibling::plate` | C |
| 13 | `count(//plate \| //cupboard)` | 5 |
| 14a | `//plate[@price="18.00"][1]` | B |
| 14b | `//plate[1][@price="18.00"]` | Empty |

## Key lessons

- `/` selects direct children; `//` searches descendants.
- `//plate[1]` differs from `(//plate)[1]`.
- `count()` returns a number; `sum()` adds numeric values.
- `[plate]` checks for a direct child named `plate`.
- Predicate order changes the result.


## Completion
- [x] Predicted all expressions.
- [x] Reviewed mistakes.
- [x] Verified XML well-formedness.
- [x] Verified all XPath expressions with xmllint.