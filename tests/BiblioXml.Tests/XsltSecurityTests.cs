using System.Xml.Xsl;
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class XsltSecurityTests
{
    private readonly XsltTransformer _transformer = new();

    [Fact]
    public void Transform_ExternalDocumentAccess_IsRejected()
    {
        const string xml = "<root/>";

        const string stylesheet = """
            <xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                <xsl:template match="/">
                    <result>
                    <xsl:value-of select="document('/etc/hostname')"/>
                    </result>
                </xsl:template>
                </xsl:stylesheet>
            """;

        Assert.ThrowsAny<XsltException>(
            () => _transformer.Transform(xml, stylesheet));
    }

    [Fact]
    public void Transform_ScriptExecution_IsRejected()
    {
        const string xml = "<root/>";

        const string stylesheet = """
            <xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:msxsl="urn:schemas-microsoft-com:xslt"
                xmlns:user="urn:test">
                <msxsl:script language="C#" implements-prefix="user">
                    public string GetValue() { return "executed"; }
                </msxsl:script>
                <xsl:template match="/">
                    <result>
                    <xsl:value-of select="user:GetValue()"/>
                    </result>
                </xsl:template>
            </xsl:stylesheet>
            """;

        Assert.ThrowsAny<XsltException>(
            () => _transformer.Transform(xml, stylesheet));
    }

    [Fact]
    public void Transform_UndefinedVariable_IsRejected()
    {
        const string xml = "<root/>";

        const string stylesheet = """
            <xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                <xsl:template match="/">
                    <result>
                    <xsl:value-of select="$missing"/>
                    </result>
                </xsl:template>
            </xsl:stylesheet>
            """;

        Assert.ThrowsAny<XsltException>(
            () => _transformer.Transform(xml, stylesheet));
    }

    [Fact]
    public void Transform_MalformedStylesheet_IsRejected()
    {
        const string xml = "<root/>";
        const string stylesheet = "<xsl:stylesheet>";

        Assert.ThrowsAny<Exception>(
            () => _transformer.Transform(xml, stylesheet));
    }

    [Fact]
    public void Transform_TerminatingMessage_IsRejected()
    {
        const string xml = "<root/>";

        const string stylesheet = """
            <xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                <xsl:template match="/">
                    <xsl:message terminate="yes">
                    Transformation stopped.
                    </xsl:message>
                    <result/>
                </xsl:template>
            </xsl:stylesheet>
            """;

        Assert.ThrowsAny<XsltException>(
            () => _transformer.Transform(xml, stylesheet));
    }
}