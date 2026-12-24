using BiblioXml.Core;

namespace BiblioXml.Tests;

public class PublicationFinderTests
{
    private static string Sample =>
        TestFiles.Read("examples/xpath/sample-library.xml");

    private readonly PublicationFinder _finder = new();

    private IReadOnlyList<PublicationSummary> Find(
        PublicationFilter? filter = null) =>
        _finder.Find(Sample, filter ?? new PublicationFilter());

    private string[] Ids(PublicationFilter filter) =>
        Find(filter).Select(p => p.Id).ToArray();

    [Fact]
    public void Find_NoFilters_ReturnsAllPublications()
    {
        Assert.Equal(
            new[] { "b1", "b2", "b3", "a1", "t1" },
            Ids(new PublicationFilter()));
    }

    [Fact]
    public void Find_ByType_ReturnsBooks()
    {
        Assert.Equal(
            new[] { "b1", "b2", "b3" },
            Ids(new PublicationFilter(Type: "book")));
    }

    [Fact]
    public void Find_Author_IgnoresCase()
    {
        Assert.Equal(
            new[] { "a1" },
            Ids(new PublicationFilter(Author: "codd")));
    }

    [Fact]
    public void Find_AuthorWithApostrophe_Works()
    {
        Assert.Equal(
            new[] { "b3" },
            Ids(new PublicationFilter(Author: "O'Brien")));
    }

    [Fact]
    public void Find_Title_IgnoresCase()
    {
        Assert.Equal(
            new[] { "b2" },
            Ids(new PublicationFilter(Title: "prejudice")));
    }

    [Fact]
    public void Find_YearFrom_ReturnsMatchingPublications()
    {
        Assert.Equal(
            new[] { "b1", "b3" },
            Ids(new PublicationFilter(YearFrom: 1990)));
    }

    [Fact]
    public void Find_YearTo_ReturnsMatchingPublications()
    {
        Assert.Equal(
            new[] { "b2", "t1" },
            Ids(new PublicationFilter(YearTo: 1940)));
    }

    [Fact]
    public void Find_YearRange_ReturnsMatchingPublications()
    {
        Assert.Equal(
            new[] { "a1", "t1" },
            Ids(new PublicationFilter(
                YearFrom: 1900,
                YearTo: 2000)));
    }

    [Fact]
    public void Find_Cites_ReturnsReferencingPublications()
    {
        Assert.Equal(
            new[] { "b1", "b3" },
            Ids(new PublicationFilter(Cites: "a1")));
    }

    [Fact]
    public void Find_CombinedFilters_ReturnsMatchingBooks()
    {
        Assert.Equal(
            new[] { "b1", "b3" },
            Ids(new PublicationFilter(
                Type: "book",
                YearFrom: 2000,
                Cites: "a1")));
    }

    [Fact]
    public void Find_InjectionAttempt_DoesNotMatchAnything()
    {
        Assert.Empty(
            Find(new PublicationFilter(
                Author: "x' or '1'='1")));
    }

    [Fact]
    public void Find_BothQuoteKinds_DoesNotThrow()
    {
        Assert.Empty(
            Find(new PublicationFilter(
                Author: "O'Br\"ien")));
    }

    [Fact]
    public void Find_UnknownType_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => Find(new PublicationFilter(Type: "poster")));
    }

    [Fact]
    public void Find_Thesis_ReturnsCorrectSummary()
    {
        PublicationSummary thesis =
            Assert.Single(
                Find(new PublicationFilter(Type: "thesis")));

        Assert.Equal("t1", thesis.Id);
        Assert.Equal("thesis", thesis.Type);
        Assert.Equal(
            "A Symbolic Analysis of Relay and Switching Circuits",
            thesis.Title);
        Assert.Equal(1937, thesis.Year);
    }

    [Fact]
    public void BuildExpression_BothQuoteKinds_UsesConcat()
    {
        string expression =
            PublicationFinder.BuildExpression(
                new PublicationFilter(Author: "O'Br\"ien"));

        Assert.Contains("concat(", expression);
    }
}