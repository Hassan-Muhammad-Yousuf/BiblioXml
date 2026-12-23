
using System.Xml;

namespace BiblioXml.Tests;

public class DomTourTests
{
    private static XmlDocument LoadLibrary(bool preserveWhitespace = false)
    {
        var document = new XmlDocument { PreserveWhitespace = preserveWhitespace };
        document.LoadXml(TestFiles.Read("data/library.xml"));
        return document;
    }

    [Fact]
    public void Root_HasOneChildPerPublication_WhenWhitespaceIsNotPreserved()
    {
        XmlDocument document = LoadLibrary();

        int children = document.DocumentElement!.ChildNodes.Count;

        Assert.Equal(6, children);
    }

    [Fact]
    public void Root_PreservesWhitespace_WhenRequested()
    {
        XmlDocument document = LoadLibrary(preserveWhitespace: true);

        XmlNode root = document.DocumentElement!;

        Assert.True(root.ChildNodes.Count > 6);
        Assert.Equal(XmlNodeType.Whitespace, root.FirstChild!.NodeType);
    }

    [Fact]
    public void Title_ExposesTextNodeAndInnerText()
    {
        XmlDocument document = LoadLibrary();

        XmlNamespaceManager namespaces =
            new(document.NameTable);

        namespaces.AddNamespace(
            "lib",
            "urn:biblioxml:library:1.0");

        namespaces.AddNamespace(
            "dc",
            "http://purl.org/dc/elements/1.1/");

        XmlNode title = document.SelectSingleNode(
            "/lib:library/lib:book/dc:title",
            namespaces)!;

        const string expectedTitle = "Clean Code";

        Assert.Equal(XmlNodeType.Text, title.FirstChild!.NodeType);
        Assert.Equal(expectedTitle, title.FirstChild.Value);
        Assert.Null(title.Value);
        Assert.Equal(expectedTitle, title.InnerText);
    }

    [Fact]
    public void Book_StoresIdAsAttributeNotAsChildNode()
    {
        XmlDocument document = LoadLibrary();

        XmlNamespaceManager namespaces =
            new(document.NameTable);

        namespaces.AddNamespace(
            "lib",
            "urn:biblioxml:library:1.0");

        XmlNode book = document.DocumentElement!
            .SelectSingleNode("lib:book", namespaces)!;

        Assert.Equal(1, book.Attributes!.Count);
        Assert.Equal("id", book.Attributes[0]!.Name);

        Assert.DoesNotContain(
            book.ChildNodes.Cast<XmlNode>(),
            node => node.NodeType == XmlNodeType.Attribute);
    }
}
