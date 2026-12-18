
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class DtdValidatorTests
{
    private const string Dtd = """
        <!ELEMENT library (book+)>
        <!ATTLIST library
            xmlns    CDATA #FIXED "urn:biblioxml:library:1.0"
            xmlns:dc CDATA #FIXED "http://purl.org/dc/elements/1.1/">
        <!ELEMENT book (dc:title, dc:creator+, year, isbn, cites*)>
        <!ATTLIST book id ID #REQUIRED language (en|de|fr) "en">
        <!ELEMENT dc:title (#PCDATA)>
        <!ELEMENT dc:creator (#PCDATA)>
        <!ELEMENT year (#PCDATA)>
        <!ELEMENT isbn (#PCDATA)>
        <!ELEMENT cites EMPTY>
        <!ATTLIST cites ref IDREF #REQUIRED>
        """;

    private static string BuildDocument(string books) => $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <!DOCTYPE library [
        {Dtd}
        ]>
        <library xmlns="urn:biblioxml:library:1.0"
            xmlns:dc="http://purl.org/dc/elements/1.1/">
        {books}
        </library>
        """;

    private readonly DtdValidator _validator = new();

    [Fact]
    public void Validate_ValidDocument_ReturnsValidReport()
    {
        var xml = BuildDocument("""
            <book id="b1">
                <dc:title>A</dc:title>
                <dc:creator>X</dc:creator>
                <year>2008</year>
                <isbn>1</isbn>
            </book>
            """);

        var report = _validator.Validate(xml);

        Assert.True(report.IsValid);
        Assert.Empty(report.Issues);
    }

    [Theory]
    [InlineData("""<book><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>1</isbn></book>""")]
    [InlineData("""<book id="b1"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>1</isbn></book><book id="b1"><dc:title>B</dc:title><dc:creator>Y</dc:creator><year>2009</year><isbn>2</isbn></book>""")]
    [InlineData("""<book id="b1"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>1</isbn><cites ref="b99"/></book>""")]
    [InlineData("""<book id="b1" language="xx"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>1</isbn></book>""")]
    [InlineData("""<book id="b1"><year>2008</year><dc:title>A</dc:title><dc:creator>X</dc:creator><isbn>1</isbn></book>""")]
    [InlineData("""<book id="b1"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>1</isbn><pages>10</pages></book>""")]
    public void Validate_InvalidBook_ReturnsIssues(string books)
    {
        var xml = BuildDocument(books);

        var report = _validator.Validate(xml);

        Assert.False(report.IsValid);
        Assert.NotEmpty(report.Issues);
        Assert.All(report.Issues, issue =>
            Assert.True(issue.LineNumber > 0));
    }

    [Fact]
    public void Validate_AlternativePrefixForSameNamespace_ReturnsInvalidReport()
    {
        var xml = BuildDocument("""
            <book id="b1">
                <dublin:title xmlns:dublin="http://purl.org/dc/elements/1.1/">A</dublin:title>
                <dublin:creator xmlns:dublin="http://purl.org/dc/elements/1.1/">X</dublin:creator>
                <year>2008</year>
                <isbn>1</isbn>
            </book>
            """);

        var report = _validator.Validate(xml);

        Assert.False(report.IsValid);
        Assert.NotEmpty(report.Issues);
    }

    [Fact]
    public void Validate_NotWellFormedXml_ReturnsOneIssue()
    {
        var xml = """
            <library>
                <book>
            </library>
            """;

        var report = _validator.Validate(xml);

        Assert.False(report.IsValid);
        Assert.NotEmpty(report.Issues);
        Assert.Contains(report.Issues, issue =>
            issue.Message.Contains("does not match the end tag"));
    }

    [Fact]
    public void Validate_DocumentWithoutDoctype_ReturnsInvalidReport()
    {
        var xml = """
            <library xmlns="urn:biblioxml:library:1.0"
                xmlns:dc="http://purl.org/dc/elements/1.1/">
            </library>
            """;

        var report = _validator.Validate(xml);

        Assert.False(report.IsValid);
        Assert.NotEmpty(report.Issues);
    }

    [Fact]
    public void Validate_MissingId_IsWellFormedButDtdInvalid()
    {
        var xml = BuildDocument("""
            <book>
                <dc:title>A</dc:title>
                <dc:creator>X</dc:creator>
                <year>2008</year>
                <isbn>1</isbn>
            </book>
            """);

        var wellFormednessChecker = new WellFormednessChecker();

        var wellFormedness = wellFormednessChecker.Check(xml);
        var validation = _validator.Validate(xml);

        Assert.True(wellFormedness.IsWellFormed);
        Assert.False(validation.IsValid);
    }
}
