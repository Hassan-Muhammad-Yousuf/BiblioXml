
using System.Xml;

namespace BiblioXml.Core;

internal static class DomLoader
{
    public static XmlDocument Load(string xml)
    {
        var document = new XmlDocument();

        using var stringReader = new StringReader(xml);
        using var reader = XmlReaderFactory.CreateNonValidating(stringReader);

        document.Load(reader);

        return document;
    }
}
