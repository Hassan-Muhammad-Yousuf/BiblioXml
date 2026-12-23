
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class DublinCoreReaderTests
{
    [Fact]
    public void GetTitles_ReturnsEveryDublinCoreTitle()
    {
        var reader = new DublinCoreReader();

        const string xml = """
            <library xmlns:dc="http://purl.org/dc/elements/1.1/">
                <book>
                    <dc:title>Clean Code</dc:title>
                </book>
                <book>
                    <dc:title>Post Corona</dc:title>
                </book>
                <book>
                    <dc:title>Hyperfocus</dc:title>
                </book>
            </library>
            """;

        var titles = reader.GetTitles(xml);

        Assert.Equal(
            new[] { "Clean Code", "Post Corona", "Hyperfocus" },
            titles);
    }

    [Fact]
    public void GetTitles_DifferentPrefix_StillFindsTitles()
    {
        var reader = new DublinCoreReader();

        const string xml = """
            <library xmlns:dublin="http://purl.org/dc/elements/1.1/">
                <dublin:title>Clean Code</dublin:title>
            </library>
            """;

        var titles = reader.GetTitles(xml);

        Assert.Equal(new[] { "Clean Code" }, titles);
    }

    [Fact]
    public void GetTitles_IgnoresTitlesFromOtherNamespaces()
    {
        var reader = new DublinCoreReader();

        const string xml = """
            <library xmlns="urn:biblioxml:library:1.0"
                    xmlns:dc="http://purl.org/dc/elements/1.1/"
                    xmlns:p="urn:person">

                <dc:title>Clean Code</dc:title>
                <title>Not Dublin Core</title>
                <p:title>Also Not Dublin Core</p:title>

            </library>
            """;

        var titles = reader.GetTitles(xml);

        Assert.Equal(new[] { "Clean Code" }, titles);
    }

    [Fact]
    public void WellFormednessChecker_UndeclaredPrefix_ReportsFailure()
    {
        var checker = new WellFormednessChecker();

        const string xml = """
            <library>
                <dc:title>Clean Code</dc:title>
            </library>
            """;

        var result = checker.Check(xml);

        Assert.False(result.IsWellFormed);
    }

    [Fact]
    public void GetTitles_WithInternalDtd_ReturnsTitle()
    {
        const string xml = """
            <?xml version="1.0"?>
            <!DOCTYPE library [ <!ELEMENT library ANY> ]>
            <library xmlns:dc="http://purl.org/dc/elements/1.1/">
                <dc:title>A</dc:title>
            </library>
            """;

        var reader = new DublinCoreReader();

        var titles = reader.GetTitles(xml);

        Assert.Single(titles);
        Assert.Equal("A", titles[0]);
    }

    [Fact]
    public void GetTitles_AlternativePrefixForSameNamespace_ReturnsTitle()
    {
        const string xml = """
            <library xmlns="urn:biblioxml:library:1.0"
                    xmlns:dublin="http://purl.org/dc/elements/1.1/">
                <book>
                    <dublin:title>Clean Code</dublin:title>
                </book>
            </library>
            """;

        var reader = new DublinCoreReader();

        var titles = reader.GetTitles(xml);

        Assert.Equal(new[] { "Clean Code" }, titles);
    }

    [Fact]
    public void GetTitles_OneOfEachPublication_ReturnsThreeTitles()
    {
        string xml = TestFiles.Read(
            "data/xsd-fixtures/valid/one-of-each.xml");

        var reader = new DublinCoreReader();

        var titles = reader.GetTitles(xml);

        Assert.Equal(3, titles.Count);
    }
}
