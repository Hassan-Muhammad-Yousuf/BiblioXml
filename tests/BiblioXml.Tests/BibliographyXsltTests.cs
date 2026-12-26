using BiblioXml.Core;

namespace BiblioXml.Tests;

public class BibliographyXsltTests
{
    private static readonly string XmlPath =
        Path.Combine(AppContext.BaseDirectory,
            "examples", "xpath", "sample-library.xml");

    private static readonly string XsltPath =
        Path.Combine(AppContext.BaseDirectory,
            "xslt", "bibliography.xsl");

    private readonly XsltTransformer _transformer = new();

    private string Transform(
        IReadOnlyDictionary<string, string>? parameters = null)
    {
        string xml = File.ReadAllText(XmlPath);
        string stylesheet = File.ReadAllText(XsltPath);

        return _transformer.Transform(xml, stylesheet, parameters);
    }

    [Fact]
    public void Transform_ProducesHtmlDocument()
    {
        string result = Transform();

        Assert.Contains("<!DOCTYPE html SYSTEM \"about:legacy-compat\">", result);
        Assert.Contains("<html lang=\"en\">", result);
        Assert.Contains("<title>BiblioXML Library</title>", result);
    }

    [Fact]
    public void Transform_IncludesCorrectPublicationSummary()
    {
        string result = Transform();

        Assert.Contains(
            "Publications: 5 (books: 3, articles: 1, theses: 1), citations: 3",
            result);
    }

    [Fact]
    public void Transform_RendersAllPublicationTypes()
    {
        string result = Transform();

        Assert.Contains("class=\"book\"", result);
        Assert.Contains("class=\"article\"", result);
        Assert.Contains("class=\"thesis\"", result);

        Assert.Contains("Clean Code", result);
        Assert.Contains("A Relational Model of Data", result);
        Assert.Contains("A Symbolic Analysis of Relay and Switching Circuits", result);
    }

    [Fact]
    public void Transform_RendersCitationLinks()
    {
        string result = Transform();

        Assert.Contains(
            "<a href=\"#a1\">A Relational Model of Data</a>",
            result);

        Assert.Contains(
            "<a href=\"#b2\">Pride &amp; Prejudice</a>",
            result);
    }

    [Fact]
    public void Transform_SortsPublicationsByYear()
    {
        string result = Transform(
            new Dictionary<string, string>
            {
                ["sortBy"] = "year"
            });

        int pride = result.IndexOf("Pride &amp; Prejudice");
        int shannon = result.IndexOf("A Symbolic Analysis");
        int codd = result.IndexOf("A Relational Model of Data");
        int obrien = result.IndexOf("Stories by O'Brien");
        int cleanCode = result.IndexOf("Clean Code");

        Assert.True(pride < shannon);
        Assert.True(shannon < codd);
        Assert.True(codd < obrien);
        Assert.True(obrien < cleanCode);
    }

    [Fact]
    public void Transform_UsesCustomPageTitle()
    {
        string result = Transform(
            new Dictionary<string, string>
            {
                ["pageTitle"] = "My Research Library"
            });

        Assert.Contains("<title>My Research Library</title>", result);
        Assert.Contains("<h1>My Research Library</h1>", result);
    }

    [Fact]
    public void Transform_HandlesEmptyLibrary()
    {
        const string xml =
            "<library xmlns=\"urn:biblioxml:library:1.0\"/>";

        string stylesheet = File.ReadAllText(XsltPath);

        string result = _transformer.Transform(xml, stylesheet);

        Assert.Contains("Publications: 0", result);
        Assert.Contains("<p class=\"empty\">No publications.</p>", result);
        Assert.DoesNotContain("class=\"sorting\"", result);
        Assert.DoesNotContain("class=\"publications\"", result);
    }
}

