# XPath Cookbook

All queries use the `lib` prefix for the library namespace and `dc` for Dublin Core.

| Tier | Intent | Expression | Expected |
|---|---|---|---|
| 1 — Paths | 1. Titles of all publications | `//lib:book/dc:title \| //lib:article/dc:title \| //lib:thesis/dc:title` | Clean Code \| Post Corona \| Hyperfocus \| Pride & Prejudice \| A Relational Model of Data for Large Shared Data Banks \| A Symbolic Analysis of Relay and Switching Circuits |
| 1 — Paths | 2. Creators of all theses | `//lib:thesis/dc:creator` | Claude E. Shannon |
| 1 — Paths | 3. Every id attribute | `//@id` | b1 \| b2 \| b3 \| b4 \| a1 \| t1 |
| 1 — Paths | 4. Number of cites elements | `count(//lib:cites)` | 2 |
| 1 — Paths | 5. Title of third publication | `(//lib:book \| //lib:article \| //lib:thesis)[3]/dc:title` | Hyperfocus |
| 1 — Paths | 6. Title of last publication | `(//lib:book \| //lib:article \| //lib:thesis)[last()]/dc:title` | A Symbolic Analysis of Relay and Switching Circuits |
| 2 — Predicates | 7. Titles of books published after 2000 | `//lib:book[lib:year > 2000]/dc:title` | Clean Code \| Post Corona \| Hyperfocus |
| 2 — Predicates | 8. Titles of publications that cite nothing | `//lib:book[not(lib:cites)]/dc:title \| //lib:article[not(lib:cites)]/dc:title \| //lib:thesis[not(lib:cites)]/dc:title` | Hyperfocus \| Pride & Prejudice \| A Relational Model of Data for Large Shared Data Banks \| A Symbolic Analysis of Relay and Switching Circuits |
| 2 — Predicates | 9. IDs of publications that cite b1 | `//*[@id = //lib:cites[@ref='b1']/../@id]/@id` | (empty) |
| 2 — Predicates | 10. DOIs of all articles | `//lib:article/lib:doi` | 10.1145/362384.362685 |
| 2 — Predicates | 11. Titles of theses with degree master | `//lib:thesis[lib:degree='master']/dc:title` | A Symbolic Analysis of Relay and Switching Circuits |
| 2 — Predicates | 12. Titles of publications with more than one creator | `//lib:book[count(dc:creator) > 1]/dc:title` (sample fixture) | Stories by O'Brien |
| 3 — Axes | 13. Title right after publication b2 | `//lib:book[@id='b2']/following-sibling::*[1]/dc:title` | Hyperfocus |
| 3 — Axes | 14. IDs of publications before first article | `//lib:article[1]/preceding-sibling::*/@id` | b1 \| b2 \| b3 \| b4 |
| 3 — Axes | 15. Names of ancestors of year 1937 | `concat(name(//lib:year[.='1937']/..), ' \| ', name(//lib:year[.='1937']/../..))` | thesis \| library |
| 3 — Axes | 16. Titles of publications cited by b1 | `//*[@id = //lib:book[@id='b1']/lib:cites/@ref]/dc:title` | A Relational Model of Data for Large Shared Data Banks |
| 4 — Functions | 17a. Number of publications | `count(//lib:book \| //lib:article \| //lib:thesis)` | 6 |
| 4 — Functions | 17b. Average publication year | `sum(//lib:year) div count(//lib:year)` | 1961 |
| 4 — Functions | 18. Titles starting with A | `//dc:title[starts-with(., 'A')]` | A Relational Model of Data for Large Shared Data Banks \| A Symbolic Analysis of Relay and Switching Circuits |
| 4 — Functions | 19. Titles containing code, ignoring case | `//dc:title[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'code')]` | Clean Code |
| 4 — Functions | 20. Earliest year | `//lib:year[not(. > //lib:year)]` | 1813 |
| 4 — Functions | 21. Build Clean Code (2008) | `concat(//lib:book[1]/dc:title, ' (', //lib:book[1]/lib:year, ')')` | Clean Code (2008) |
| 4 — Functions | 22. Thesis with doctorate degree? | `boolean(//lib:thesis[lib:degree='doctorate'])` | false |

Note: Query 12 uses `examples/xpath/sample-library.xml`, because the main library has no publication with multiple creators. Query 15 uses `name()` to return ancestor element names in the order nearest ancestor first.