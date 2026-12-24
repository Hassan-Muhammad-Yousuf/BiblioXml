using System.Text;
using System.Xml;

namespace BiblioXml.Core;

public class LibraryGenerator
{
    public void Write(Stream output, int bookCount)
    {
        ArgumentNullException.ThrowIfNull(output);

        if (bookCount < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(bookCount),
                "Book count must be at least 1.");
        }

        var settings = new XmlWriterSettings
        {
            Indent = true,
            Encoding = new UTF8Encoding(false)
        };

        using var writer = XmlWriter.Create(output, settings);

        writer.WriteStartDocument();
        writer.WriteStartElement("library", Namespaces.Library);
        writer.WriteAttributeString(
            "xmlns", "dc", null, Namespaces.DublinCore);

        for (int i = 1; i <= bookCount; i++)
        {
            writer.WriteStartElement("book", Namespaces.Library);
            writer.WriteAttributeString("id", $"b{i}");

            writer.WriteElementString(
                "title", Namespaces.DublinCore, $"Book {i}");

            writer.WriteElementString(
                "creator", Namespaces.DublinCore,
                $"Author {i % 1000}");

            writer.WriteElementString(
                "year", Namespaces.Library,
                (1900 + i % 120).ToString());

            writer.WriteElementString(
                "isbn", Namespaces.Library, MakeIsbn(i));

            writer.WriteEndElement();
        }

        writer.WriteEndElement();
        writer.WriteEndDocument();
    }

    private static string MakeIsbn(int number)
    {
        string first12 =
            "978" + (number % 1_000_000_000).ToString("D9");

        return first12 + Isbn13.ComputeCheckDigit(first12);
    }
}