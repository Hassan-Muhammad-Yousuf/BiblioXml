
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class StatisticsHandlerTests
{
    private static LibraryStatistics GetStatistics(string xml)
    {
        var handler = new StatisticsHandler();
        var parser = new SaxStyleParser();

        parser.Parse(xml, handler);

        return handler.Result;
    }

    [Fact]
    public void EmptyLibrary_ReturnsZeroStatistics()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0" />
            """;

        LibraryStatistics result = GetStatistics(xml);

        Assert.Equal(0, result.Books);
        Assert.Equal(0, result.Articles);
        Assert.Equal(0, result.Theses);
        Assert.Equal(0, result.Publications);
        Assert.Equal(0, result.Citations);
        Assert.Equal(0, result.DistinctCreators);
        Assert.Null(result.EarliestYear);
        Assert.Null(result.LatestYear);
    }

    [Fact]
    public void CountsPublicationsCitationsCreatorsAndYears()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0"
                    xmlns:dc="http://purl.org/dc/elements/1.1/">
                <book>
                    <dc:creator>Alice</dc:creator>
                    <year>2008</year>
                    <cites ref="a1" />
                </book>
                <article>
                    <dc:creator>Bob</dc:creator>
                    <year>1995</year>
                </article>
                <thesis>
                    <dc:creator>Carol</dc:creator>
                    <year>2020</year>
                    <cites ref="b1" />
                </thesis>
            </library>
            """;

        LibraryStatistics result = GetStatistics(xml);

        Assert.Equal(1, result.Books);
        Assert.Equal(1, result.Articles);
        Assert.Equal(1, result.Theses);
        Assert.Equal(3, result.Publications);
        Assert.Equal(2, result.Citations);
        Assert.Equal(3, result.DistinctCreators);
        Assert.Equal(1995, result.EarliestYear);
        Assert.Equal(2020, result.LatestYear);
    }

    [Fact]
    public void RepeatedCreator_IsCountedOnlyOnce()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0"
                    xmlns:dc="http://purl.org/dc/elements/1.1/">
                <book>
                    <dc:creator>Alice</dc:creator>
                    <year>2008</year>
                </book>
                <article>
                    <dc:creator>Alice</dc:creator>
                    <year>2015</year>
                </article>
            </library>
            """;

        LibraryStatistics result = GetStatistics(xml);

        Assert.Equal(2, result.Publications);
        Assert.Equal(1, result.DistinctCreators);
    }

    [Fact]
    public void YearInAnotherNamespace_IsIgnored()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0"
                    xmlns:other="urn:example:other">
                <book>
                    <other:year>1900</other:year>
                    <year>2008</year>
                </book>
            </library>
            """;

        LibraryStatistics result = GetStatistics(xml);

        Assert.Equal(2008, result.EarliestYear);
        Assert.Equal(2008, result.LatestYear);
    }

    [Fact]
    public void OneOfEachFixture_ReturnsExpectedStatistics()
    {
        string xml = TestFiles.Read(
            "data/xsd-fixtures/valid/one-of-each.xml");

        LibraryStatistics result = GetStatistics(xml);

        // Expected values for this fixture will be added
        // after checking its contents.
        Assert.Equal(1, result.Books);
        Assert.Equal(1, result.Articles);
        Assert.Equal(1, result.Theses);
        Assert.Equal(3, result.Publications);
        Assert.Equal(3, result.Citations);
        Assert.Equal(3, result.DistinctCreators);
        Assert.Equal(2020, result.EarliestYear);
        Assert.Equal(2023, result.LatestYear);
    }
}
