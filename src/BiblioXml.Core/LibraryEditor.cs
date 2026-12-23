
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

        // Create the book in the library namespace.
        XmlElement bookElement =
            document.CreateElement("book", Namespaces.Library);

        // Add required ID attribute.
        bookElement.SetAttribute("id", book.Id);

        // Add language only when supplied.
        if (book.Language is not null)
        {
            bookElement.SetAttribute("language", book.Language);
        }

        // Add Dublin Core title.
        bookElement.AppendChild(
            CreateTextElement(
                document,
                "dc:title",
                Namespaces.DublinCore,
                book.Title));

        // Add one Dublin Core creator per author.
        foreach (string creator in book.Creators)
        {
            bookElement.AppendChild(
                CreateTextElement(
                    document,
                    "dc:creator",
                    Namespaces.DublinCore,
                    creator));
        }

        // Add publication year.
        bookElement.AppendChild(
            CreateTextElement(
                document,
                "year",
                Namespaces.Library,
                book.Year.ToString()));

        // Add ISBN.
        bookElement.AppendChild(
            CreateTextElement(
                document,
                "isbn",
                Namespaces.Library,
                book.Isbn));

        // Append the completed book to the library.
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
