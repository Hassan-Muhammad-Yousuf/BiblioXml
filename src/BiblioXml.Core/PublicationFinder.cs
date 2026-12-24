using System.Xml;
using System.Xml.XPath;

namespace BiblioXml.Core;

public class PublicationFinder
{
    private const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Lower = "abcdefghijklmnopqrstuvwxyz";

    public IReadOnlyList<PublicationSummary> Find(
        string libraryXml,
        PublicationFilter filter)
    {
        string expression = BuildExpression(filter);

        using var stringReader = new StringReader(libraryXml);
        using var reader =
            XmlReaderFactory.CreateNonValidating(stringReader);

        XPathNavigator navigator =
            new XPathDocument(reader).CreateNavigator();

        XmlNamespaceManager namespaces =
            XPathNamespaces.CreateManager(navigator.NameTable, null);

        XPathExpression compiled = navigator.Compile(expression);
        compiled.SetContext(namespaces);

        var results = new List<PublicationSummary>();

        foreach (XPathNavigator node in navigator.Select(compiled))
        {
            string id = node.GetAttribute("id", "");

            string title =
                node.SelectSingleNode("dc:title", namespaces)?.Value ?? "";

            string? yearText =
                node.SelectSingleNode("lib:year", namespaces)?.Value;

            int? year =
                int.TryParse(yearText, out int parsed) ? parsed : null;

            results.Add(
                new PublicationSummary(
                    id,
                    node.LocalName,
                    title,
                    year));
        }

        return results;
    }

    public static string BuildExpression(PublicationFilter filter)
    {
        string step = filter.Type switch
        {
            null => "*",
            "book" => "lib:book",
            "article" => "lib:article",
            "thesis" => "lib:thesis",
            _ => throw new ArgumentException(
                $"Unsupported publication type: {filter.Type}",
                nameof(filter))
        };

        string expression = $"/lib:library/{step}";

        if (filter.Author is not null)
        {
            expression +=
                $"[dc:creator[contains({Fold(".")}, {Quote(filter.Author.ToLowerInvariant())})]]";
        }

        if (filter.Title is not null)
        {
            expression +=
                $"[dc:title[contains({Fold(".")}, {Quote(filter.Title.ToLowerInvariant())})]]";
        }

        if (filter.YearFrom.HasValue)
        {
            expression +=
                $"[lib:year >= {filter.YearFrom.Value}]";
        }

        if (filter.YearTo.HasValue)
        {
            expression +=
                $"[lib:year <= {filter.YearTo.Value}]";
        }

        if (filter.Cites is not null)
        {
            expression +=
                $"[lib:cites/@ref = {Quote(filter.Cites)}]";
        }

        return expression;
    }

    private static string Fold(string expression) =>
        $"translate({expression}, '{Upper}', '{Lower}')";

    private static string Quote(string value)
    {
        if (!value.Contains('\''))
        {
            return $"'{value}'";
        }

        if (!value.Contains('"'))
        {
            return $"\"{value}\"";
        }

        string[] pieces = value.Split('\'');

        string arguments =
            string.Join(
                ", \"'\", ",
                pieces.Select(piece => $"'{piece}'"));

        return $"concat({arguments})";
    }
}