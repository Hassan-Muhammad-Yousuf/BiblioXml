PublicationType  (abstract)      title, creator+, year       @id, @language
├── BookType                     + isbn, cites*
├── ArticleType                  + journal, doi?, cites*
└── SingleAuthorPublicationType  (abstract, restriction)     creator: exactly 1
    └── ThesisType               + university, degree, cites*

BookType
> title, creator+, year, isbn, cites*
ArticleType
>title, creator+, year, journal, doi?, cittes*
ThesisType
> title, creator, year, university, degree, cites*

Common Attributes
> id:required, xs:ID
> Language: optional, default to en

Inheritance Rules
> PublicationType defines the common publication structure.
> BookType and ArticleType extend it.
> SingleAuthorPublicationType restricts creator to exactly one.
> ThesisType extends the single-autor type.