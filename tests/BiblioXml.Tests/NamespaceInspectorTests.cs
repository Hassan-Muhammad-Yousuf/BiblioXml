
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class NamespaceInspectorTests
{
    [Fact]
    public void ListElements_PrefixedElement_ReportsItsNamespaceUri()
    {
        var inspector = new NamespaceInspector();

        const string xml = """
            <library xmlns="urn:biblioxml:library:1.0"
                xmlns:dc="http://purl.org/dc/elements/1.1/">
                <dc:title>Clean Code</dc:title>
            </library>
            """;

        var elements = inspector.ListElements(xml);

        var title = elements.Single(e => e.LocalName == "title");

        Assert.Equal("dc", title.Prefix);
        Assert.Equal(
            "http://purl.org/dc/elements/1.1/",
            title.NamespaceUri);
    }

    [Fact]
    public void ListElements_DefaultNamespaceElement_ReportsDefaultUri()
    {
        var inspector = new NamespaceInspector();

        const string xml = """
            <library xmlns="urn:biblioxml:library:1.0">
                <book />
            </library>
            """;

        var elements = inspector.ListElements(xml);

        var book = elements.Single(e => e.LocalName == "book");

        Assert.Equal("", book.Prefix);
        Assert.Equal(
            "urn:biblioxml:library:1.0",
            book.NamespaceUri);
    }

    [Fact]
    public void ListElements_NoNamespace_ReportsEmptyNamespaceUri()
    {
        var inspector = new NamespaceInspector();

        const string xml = """
            <library>
                <book />
            </library>
            """;

        var elements = inspector.ListElements(xml);

        var book = elements.Single(e => e.LocalName == "book");

        Assert.Equal("", book.Prefix);
        Assert.Equal("", book.NamespaceUri);
    }

    [Fact]
    public void ListElements_WithInternalDtd_ReturnsExpectedElements()
    {
        const string xml = """
            <?xml version="1.0"?>
            <!DOCTYPE library [ <!ELEMENT library ANY> ]>
            <library xmlns:dc="http://purl.org/dc/elements/1.1/">
                <dc:title>A</dc:title>
            </library>
            """;

        var inspector = new NamespaceInspector();

        var elements = inspector.ListElements(xml);

        Assert.Equal(2, elements.Count);
        Assert.Equal("library", elements[0].LocalName);
        Assert.Equal("title", elements[1].LocalName);
        Assert.Equal(
            "http://purl.org/dc/elements/1.1/",
            elements[1].NamespaceUri);
    }
}
