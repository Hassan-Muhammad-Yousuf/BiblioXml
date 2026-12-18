
using BiblioXml.Core;
using Xunit;

namespace BiblioXml.Tests;

public class WellFormednessCheckerTests
{
    private readonly WellFormednessChecker _checker = new();

    [Fact]
    public void Check_ValidXml_ReturnsSuccess()
    {
        var xml = "<library><book><title>Dune</title></book></library>";

        var result = _checker.Check(xml);

        Assert.True(result.IsWellFormed);
        Assert.Null(result.ErrorMessage);
    }

    [Theory]
    [InlineData("<book><title>Dune</book></title>")]
    [InlineData("<book id=7><title>Dune</title></book>")]
    [InlineData("<book><title>Dune</title></book><book></book>")]
    [InlineData("<book><title>Pride & Prejudice</title></book>")]
    [InlineData("<Book><title>Dune</title></book>")]
    public void Check_InvalidXml_ReturnsFailure(string xml)
    {
        var result = _checker.Check(xml);

        Assert.False(result.IsWellFormed);
        Assert.NotNull(result.ErrorMessage);
        Assert.True(result.LineNumber > 0);
        Assert.True(result.LinePosition > 0);
    }

    [Fact]
    public void Check_InvalidXmlOnSecondLine_ReturnsCorrectLineNumber()
    {
        var xml = "<book>\n<title>Dune</book>";

        var result = _checker.Check(xml);

        Assert.False(result.IsWellFormed);
        Assert.Equal(2, result.LineNumber);
    }

    [Fact]
    public void Check_WithInternalDtd_ReturnsWellFormed()
    {
        const string xml = """
            <?xml version="1.0"?>
            <!DOCTYPE library [ <!ELEMENT library ANY> ]>
            <library xmlns:dc="http://purl.org/dc/elements/1.1/">
                <dc:title>A</dc:title>
            </library>
            """;

        var checker = new WellFormednessChecker();

        var result = checker.Check(xml);

        Assert.True(result.IsWellFormed);
    }
}
