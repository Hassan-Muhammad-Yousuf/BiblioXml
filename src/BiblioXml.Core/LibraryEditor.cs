
using System.Text;
using System.Xml;

namespace BiblioXml.Core;

public class LibraryEditor
{
    public string AddBook(string libraryXml, NewBook book)
    {
        ArgumentNullException.ThrowIfNull(book);

        XmlDocument document = DomLoader.Load(libraryXml);

        XmlElement root = document.DocumentElement
            ?? throw new InvalidOperationException(
                "The document has no root element.");

        XmlElement bookElement =
            document.CreateElement("book", Namespaces.Library);

        bookElement.SetAttribute("id", book.Id);

        if (book.Language is not null)
        {
            bookElement.SetAttribute("language", book.Language);
        }

        // Preserve the XSD sequence: title, creator(s), year, then ISBN.

        bookElement.AppendChild(
            CreateTextElement(
                document,
                "dc:title",
                Namespaces.DublinCore,
                book.Title));

        foreach (string creator in book.Creators)
        {
            bookElement.AppendChild(
                CreateTextElement(
                    document,
                    "dc:creator",
                    Namespaces.DublinCore,
                    creator));
        }

        bookElement.AppendChild(
            CreateTextElement(
                document,
                "year",
                Namespaces.Library,
                book.Year.ToString()));

        bookElement.AppendChild(
            CreateTextElement(
                document,
                "isbn",
                Namespaces.Library,
                book.Isbn));

        root.AppendChild(bookElement);

        return Serialize(document);
    }

    private static XmlElement CreateTextElement(
        XmlDocument document,
        string qualifiedName,
        string namespaceUri,
        string text)
    {
        XmlElement element =
            document.CreateElement(qualifiedName, namespaceUri);

        element.InnerText = text;

        return element;
    }

    private static string Serialize(XmlDocument document)
    {
        var settings = new XmlWriterSettings
        {
            Indent = true,
            IndentChars = "    ",
            Encoding = new UTF8Encoding(false)
        };

        using var stream = new MemoryStream();

        using (var writer = XmlWriter.Create(stream, settings))
        {
            document.Save(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
