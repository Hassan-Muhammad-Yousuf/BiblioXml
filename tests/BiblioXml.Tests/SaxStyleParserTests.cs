
using BiblioXml.Core;

namespace BiblioXml.Tests;

internal class RecordingHandler : ISaxHandler
{
    public List<string> Events { get; } = new();

    public void StartElement(
        string namespaceUri,
        string localName,
        IReadOnlyDictionary<string, string> attributes) =>
        Events.Add(attributes.Count == 0
            ? $"start:{localName}"
            : $"start:{localName}[{string.Join(",", attributes.Select(a => $"{a.Key}={a.Value}"))}]");

    public void EndElement(string namespaceUri, string localName) =>
        Events.Add($"end:{localName}");

    public void Characters(string text) =>
        Events.Add($"chars:{text}");
}

internal class NamespaceRecordingHandler : ISaxHandler
{
    private readonly Action<string> _recordNamespace;

    public NamespaceRecordingHandler(Action<string> recordNamespace)
    {
        _recordNamespace = recordNamespace;
    }

    public void StartElement(
        string namespaceUri,
        string localName,
        IReadOnlyDictionary<string, string> attributes)
    {
        _recordNamespace(namespaceUri);
    }

    public void EndElement(string namespaceUri, string localName) { }

    public void Characters(string text) { }
}

public class SaxStyleParserTests
{
    [Fact]
    public void Parse_DeckPersonExample_ProducesTheFiveEvents()
    {
        var handler = new RecordingHandler();

        new SaxStyleParser().Parse(
            "<Person><Alter>12</Alter></Person>", handler);

        Assert.Equal(
            new[]
            {
                "start:Person",
                "start:Alter",
                "chars:12",
                "end:Alter",
                "end:Person"
            },
            handler.Events);
    }

    [Fact]
    public void Parse_ElementWithAttribute_ReportsAttribute()
    {
        var handler = new RecordingHandler();

        new SaxStyleParser().Parse("<Book k=\"v\" />", handler);

        Assert.Equal(
            new[] { "start:Book[k=v]", "end:Book" },
            handler.Events);
    }

    [Fact]
    public void Parse_EmptyElement_ProducesStartAndEnd()
    {
        var handler = new RecordingHandler();

        new SaxStyleParser().Parse("<Book />", handler);

        Assert.Equal(
            new[] { "start:Book", "end:Book" },
            handler.Events);
    }

    [Fact]
    public void Parse_Entity_ProducesDecodedCharacter()
    {
        var handler = new RecordingHandler();

        new SaxStyleParser().Parse(
            "<title>Tom &amp; Jerry</title>", handler);

        Assert.Contains("chars:Tom & Jerry", handler.Events);
    }

    [Fact]
    public void Parse_CData_ProducesCharacters()
    {
        var handler = new RecordingHandler();

        new SaxStyleParser().Parse(
            "<title><![CDATA[Hello World]]></title>", handler);

        Assert.Contains("chars:Hello World", handler.Events);
    }

    [Fact]
    public void Parse_WhitespaceBetweenElements_ProducesExpectedEvents()
    {
        var handler = new RecordingHandler();

        new SaxStyleParser().Parse(
            "<root>\n  <child>text</child>\n</root>", handler);

        Assert.Equal(
            new[]
            {
                "start:root",
                "start:child",
                "chars:text",
                "end:child",
                "end:root"
            },
            handler.Events);
    }

    [Fact]
    public void Parse_NamespacedElement_PassesNamespaceUri()
    {
        string? receivedNamespace = null;

        var handler = new NamespaceRecordingHandler(
            uri => receivedNamespace = uri);

        new SaxStyleParser().Parse(
            "<root xmlns=\"urn:test\"><child /></root>", handler);

        Assert.Equal("urn:test", receivedNamespace);
    }
}
