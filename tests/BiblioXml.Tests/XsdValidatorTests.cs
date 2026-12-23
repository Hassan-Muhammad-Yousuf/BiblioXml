using System.Xml.Schema;
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class XsdValidatorTests
{
    [Theory]
    [InlineData("data/invalid-xsd/year-not-a-year.xml")]
    [InlineData("data/invalid-xsd/year-out-of-range.xml")]
    [InlineData("data/invalid-xsd/isbn-bad-format.xml")]
    [InlineData("data/invalid-xsd/empty-title.xml")]
    public void Validate_InvalidXsdFile_IsDtdValidButXsdInvalid(
        string relativePath)
    {
        string path = Path.Combine(AppContext.BaseDirectory, relativePath);
        string xml = File.ReadAllText(path);

        var dtdReport = new DtdValidator().Validate(xml, path);
        var xsdReport = new XsdValidator().Validate(xml, LoadSchemas());

        Assert.True(dtdReport.IsValid);
        Assert.False(xsdReport.IsValid);
        Assert.NotEmpty(xsdReport.Issues);
    }
    
    [Theory]
    [InlineData("""<book id="b1"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>thirty</year><isbn>9780132350884</isbn></book>""")]
    [InlineData("""<book id="b1"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>1200</year><isbn>9780132350884</isbn></book>""")]
    [InlineData("""<book id="b1"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>978-0132350884</isbn></book>""")]
    [InlineData("""<book id="b1"><dc:title></dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>9780132350884</isbn></book>""")]
    [InlineData("""<book id="b1"><dc:title>   </dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>9780132350884</isbn></book>""")]
    [InlineData("""<book><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>9780132350884</isbn></book>""")]
    [InlineData("""<book id="b1"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>9780132350884</isbn></book><book id="b1"><dc:title>B</dc:title><dc:creator>Y</dc:creator><year>2009</year><isbn>9780593332214</isbn></book>""")]
    [InlineData("""<book id="b1"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>9780132350884</isbn><cites ref="b999"/></book>""")]
    [InlineData("""<book id="b1" language="xx"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>9780132350884</isbn></book>""")]
    [InlineData("""<book id="b1"><year>2008</year><dc:title>A</dc:title><dc:creator>X</dc:creator><isbn>9780132350884</isbn></book>""")]
    [InlineData("""<book id="b1"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>9780132350884</isbn><pages>10</pages></book>""")]
    [InlineData("""<book id="1b"><dc:title>A</dc:title><dc:creator>X</dc:creator><year>2008</year><isbn>9780132350884</isbn></book>""")]
    
    public void Validate_InvalidDocument_ReturnsIssues(string books)
    {
        var validator = new XsdValidator();
        string xml = BuildDocument(books);

        var report = validator.Validate(xml, LoadSchemas());

        Assert.False(report.IsValid);
        Assert.NotEmpty(report.Issues);
        Assert.All(report.Issues, issue =>
            Assert.True(issue.LineNumber > 0));
    }
    
    private static string ReadFile(string relativePath) =>
        File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, relativePath));

    private static string[] LoadSchemas() =>
    [
        ReadFile("schemas/library.xsd"),
        ReadFile("schemas/dc.xsd")
    ];

    private static string BuildDocument(string books) => $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <library xmlns="urn:biblioxml:library:1.0"
                xmlns:dc="http://purl.org/dc/elements/1.1/">
        {books}
        </library>
        """;

    [Fact]
    public void Validate_ShippedLibraryFile_IsValid()
    {
        var validator = new XsdValidator();
        string xml = ReadFile("data/library.xml");

        var report = validator.Validate(xml, LoadSchemas());

        Assert.True(report.IsValid,
            string.Join(Environment.NewLine,
                report.Issues.Select(i => i.Message)));
        Assert.Empty(report.Issues);
    }

    [Fact]
    public void Validate_AlternativePrefixForSameNamespace_IsValid()
    {
        string xml = BuildDocument("""
            <book id="b1">
                <dublin:title xmlns:dublin="http://purl.org/dc/elements/1.1/">A</dublin:title>
                <dublin:creator xmlns:dublin="http://purl.org/dc/elements/1.1/">X</dublin:creator>
                <year>2008</year>
                <isbn>9780132350884</isbn>
            </book>
            """);

        var report = new XsdValidator().Validate(xml, LoadSchemas());

        Assert.True(report.IsValid,
            string.Join(Environment.NewLine,
                report.Issues.Select(i => i.Message)));
    }

    [Fact]
    public void Validate_WrongRootNamespace_IsInvalid()
    {
        string xml = """
            <library xmlns="urn:other"
                    xmlns:dc="http://purl.org/dc/elements/1.1/">
                <book id="b1">
                    <dc:title>A</dc:title>
                    <dc:creator>X</dc:creator>
                    <year>2008</year>
                    <isbn>9780132350884</isbn>
                </book>
            </library>
            """;

        var report = new XsdValidator().Validate(xml, LoadSchemas());

        Assert.False(report.IsValid);
        Assert.NotEmpty(report.Issues);
    }

    [Fact]
    public void Validate_NotWellFormedXml_ReturnsIssue()
    {
        string xml = """
            <library>
                <book>
            </library>
            """;

        var report = new XsdValidator().Validate(xml, LoadSchemas());

        Assert.False(report.IsValid);
        Assert.NotEmpty(report.Issues);
        Assert.All(report.Issues, issue =>
            Assert.True(issue.LineNumber > 0));
    }

    [Fact]
    public void Validate_MissingImportedSchema_ThrowsXmlSchemaException()
    {
        string xml = ReadFile("data/library.xml");
        string librarySchema = ReadFile("schemas/library.xsd");

        var exception = Assert.Throws<XmlSchemaException>(() =>
            new XsdValidator().Validate(xml, [librarySchema]));

        Assert.NotNull(exception);
    }
}

