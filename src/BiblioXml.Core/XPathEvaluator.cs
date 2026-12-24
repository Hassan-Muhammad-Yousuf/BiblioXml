
using System.Globalization;
using System.Xml;
using System.Xml.XPath;

namespace BiblioXml.Core;

public class XPathEvaluator
{
    public XPathResult Evaluate(
        string xml,
        string expression,
        IReadOnlyDictionary<string, string>? extraNamespaces = null)
    {
        XPathDocument document = LoadDocument(xml);
        XPathNavigator navigator = document.CreateNavigator();

        XmlNamespaceManager namespaces =
            XPathNamespaces.CreateManager(
                navigator.NameTable,
                extraNamespaces);

        XPathExpression compiled = navigator.Compile(expression);
        compiled.SetContext(namespaces);

        object result = navigator.Evaluate(compiled);

        return result switch
        {
            XPathNodeIterator nodes =>
                new XPathResult(
                    XPathResultKind.NodeSet,
                    Describe(nodes),
                    null),

            double number =>
                new XPathResult(
                    XPathResultKind.Number,
                    Array.Empty<XPathNodeSummary>(),
                    number.ToString(CultureInfo.InvariantCulture)),

            string text =>
                new XPathResult(
                    XPathResultKind.String,
                    Array.Empty<XPathNodeSummary>(),
                    text),

            bool boolean =>
                new XPathResult(
                    XPathResultKind.Boolean,
                    Array.Empty<XPathNodeSummary>(),
                    boolean ? "true" : "false"),

            _ => throw new InvalidOperationException(
                $"Unsupported XPath result type: {result.GetType().FullName}")
        };
    }

    private static List<XPathNodeSummary> Describe(XPathNodeIterator nodes)
    {
        var items = new List<XPathNodeSummary>();

        foreach (XPathNavigator node in nodes)
        {
            items.Add(
                new XPathNodeSummary(
                    node.NodeType.ToString(),
                    node.Name,
                    CollapseWhitespace(node.Value)));
        }

        return items;
    }

    private static XPathDocument LoadDocument(string xml)
    {
        using var stringReader = new StringReader(xml);
        using var reader =
            XmlReaderFactory.CreateNonValidating(stringReader);

        return new XPathDocument(reader);
    }

    private static string CollapseWhitespace(string text) =>
        string.Join(
            ' ',
            text.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries));
}
