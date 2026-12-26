using System.Text.RegularExpressions;
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class BibliographyTransformTests
{
    private static string Sample =>
        TestFiles.Read("examples/xpath/sample-library.xml");

    private static string Render(
        string libraryXml,
        Dictionary<string, string>? parameters = null) =>
        new XsltTransformer().Transform(
            libraryXml,
            TestFiles.Read("xslt/bibliography.xsl"),
            parameters);

    private static string Query(string html, string xpath) =>
        new XPathEvaluator().Evaluate(html, xpath).Scalar!;

    [Fact]
    public void Render_Sample_HasExpectedSummary()
    {
        string html = Render(Sample);

        Assert.Equal(
            "Publications: 5 (books: 3, articles: 1, theses: 1), citations: 3",
            Query(html, "normalize-space(//p[@class='summary'])"));
    }

    [Fact]
    public void Render_Sample_ProducesWellFormedXml()
    {
        string html = Render(Sample);

        var result = new WellFormednessChecker().Check(html);

        Assert.True(result.IsWellFormed, result.ErrorMessage);
    }

    [Fact]
    public void Render_Sample_DefaultOrder_IsByTitle()
    {
        string html = Render(Sample);

        var ids = new XPathEvaluator()
            .Evaluate(html, "//li/@id")
            .Nodes.Select(node => node.Value)
            .ToList();

        Assert.Equal(
            new[] { "a1", "t1", "b1", "b2", "b3" },
            ids);
    }

    [Fact]
    public void Render_Sample_SortByYear_IsCorrect()
    {
        string html = Render(
            Sample,
            new Dictionary<string, string>
            {
                ["sortBy"] = "year"
            });

        var ids = new XPathEvaluator()
            .Evaluate(html, "//li/@id")
            .Nodes.Select(node => node.Value)
            .ToList();

        Assert.Equal(
            new[] { "b2", "t1", "a1", "b3", "b1" },
            ids);
    }

    [Fact]
    public void Render_EscapesAmpersandsInTitlesAndPageTitle()
    {
        string html = Render(
            Sample,
            new Dictionary<string, string>
            {
                ["pageTitle"] = "Shelf & Co"
            });

        Assert.Contains("Pride &amp; Prejudice", html);

        Assert.Equal(
            "Pride & Prejudice",
            Query(html, "string(//span[@class='title' and contains(., 'Pride')])"));

        Assert.Contains("<title>Shelf &amp; Co</title>", html);
        Assert.Contains("<h1>Shelf &amp; Co</h1>", html);

        Assert.Equal("Shelf & Co", Query(html, "normalize-space(//title)"));
        Assert.Equal("Shelf & Co", Query(html, "normalize-space(//h1)"));
    }

    [Fact]
    public void Render_Sample_ShowsCorrectPublicationDetails()
    {
        string html = Render(Sample);

        Assert.Equal(
            "MIT, master thesis",
            Query(html, "normalize-space(//li[@id='t1']/div[@class='details'])"));

        Assert.Equal(
            "ISBN 9780141439518",
            Query(html, "normalize-space(//li[@id='b2']/div[@class='details'])"));

        Assert.Equal(
            "CACM, DOI 10.1145/362384.362685",
            Query(html, "normalize-space(//li[@id='a1']/div[@class='details'])"));
    }

    [Fact]
    public void Render_BookWithMultipleCreators_ShowsAllCreators()
    {
        string html = Render(Sample);

        Assert.Equal(
            "Flann O'Brien, Brian O'Nolan",
            Query(html, "normalize-space(//li[@id='b3']/span[@class='creators'])"));
    }

    [Fact]
    public void Render_Article_HasCorrectDoiLink()
    {
        string html = Render(Sample);

        Assert.Equal(
            "https://doi.org/10.1145/362384.362685",
            Query(
                html,
                "string(//a[starts-with(@href,'https://doi.org/')]/@href)"));
    }

    [Fact]
    public void Render_AllInternalLinks_HaveMatchingTargets()
    {
        string html = Render(Sample);

        var evaluator = new XPathEvaluator();

        var targets = evaluator
            .Evaluate(html, "//a[starts-with(@href, '#')]/@href")
            .Nodes.Select(node => node.Value.TrimStart('#'))
            .ToList();

        var ids = evaluator
            .Evaluate(html, "//@id")
            .Nodes.Select(node => node.Value)
            .ToHashSet();

        Assert.NotEmpty(targets);
        Assert.All(targets, target => Assert.Contains(target, ids));
    }

    [Fact]
    public void Render_DoesNotUseSelfClosingNonVoidElements()
    {
        string html = Render(Sample);

        var selfClosing = Regex.Matches(
            html, @"<(?!(?:meta|link|br|hr|img|input)\b)[A-Za-z][^>]*/>");

        Assert.Empty(selfClosing);
    }

    [Fact]
    public void Render_RealLibrary_PublicationCountMatchesStatistics()
    {
        string library = TestFiles.Read("data/library.xml");

        string html = Render(library);

        var handler = new StatisticsHandler();
        var parser = new SaxStyleParser();

        parser.Parse(library, handler);

        Assert.Equal(
            handler.Result.Publications,
            int.Parse(Query(html, "count(//li)")));
    }

    [Fact]
    public void Render_EmptyLibrary_ShowsEmptyMessageWithoutList()
    {
        const string emptyLibrary =
            "<library xmlns=\"urn:biblioxml:library:1.0\"/>";

        string html = Render(emptyLibrary);

        Assert.Equal(
            "No publications.",
            Query(html, "normalize-space(//p[@class='empty'])"));

        Assert.Equal("0", Query(html, "count(//ol)"));
    }

    [Fact]
    public void Render_UnknownSortValue_FallsBackToTitleOrder()
    {
        string html = Render(
            Sample,
            new Dictionary<string, string>
            {
                ["sortBy"] = "banana"
            });

        var ids = new XPathEvaluator()
            .Evaluate(html, "//li/@id")
            .Nodes.Select(node => node.Value)
            .ToList();

        Assert.Equal(
            new[] { "a1", "t1", "b1", "b2", "b3" },
            ids);

        Assert.Equal(
            "Sorted by title",
            Query(html, "normalize-space(//p[@class='sorting'])"));
    }

    [Fact]
    public void CommittedIndexHtml_MatchesFreshRender()
    {
        string fresh = Render(TestFiles.Read("data/library.xml"));
        string committed = TestFiles.Read("docs/index.html");

        Assert.Equal(
            committed.Replace("\r\n", "\n").TrimEnd(),
            fresh.Replace("\r\n", "\n").TrimEnd());
    }
}
