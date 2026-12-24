
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class XsltTransformerTests
{
    private readonly XsltTransformer _transformer = new();

    [Fact]
    public void Transform_ProducesUtf8Declaration()
    {
        const string xml = "<person><name>Hassan</name></person>";

        const string stylesheet = """
            <xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                <xsl:output method="xml" encoding="UTF-16"/>
                <xsl:template match="/">
                    <result><xsl:value-of select="/person/name"/></result>
                </xsl:template>
            </xsl:stylesheet>
            """;

        string result = _transformer.Transform(xml, stylesheet);

        Assert.Contains("encoding=\"utf-8\"", result);
        Assert.Contains("<result>Hassan</result>", result);
    }

    [Fact]
    public void Transform_SupportsParameters()
    {
        const string xml = "<person/>";

        const string stylesheet = """
            <xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                <xsl:param name="name"/>
                <xsl:template match="/">
                    <greeting><xsl:value-of select="$name"/></greeting>
                </xsl:template>
            </xsl:stylesheet>
            """;

        var parameters = new Dictionary<string, string>
        {
            ["name"] = "Hassan"
        };

        string result = _transformer.Transform(xml, stylesheet, parameters);

        Assert.Contains("<greeting>Hassan</greeting>", result);
    }

    [Fact]
    public void Transform_RespectsTextOutputMethod()
    {
        const string xml = "<person><name>Hassan</name></person>";

        const string stylesheet = """
            <xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                <xsl:output method="text"/>
                <xsl:template match="/">
                    <xsl:value-of select="/person/name"/>
                </xsl:template>
            </xsl:stylesheet>
            """;

        string result = _transformer.Transform(xml, stylesheet);

        Assert.Equal("Hassan", result);
    }
}
