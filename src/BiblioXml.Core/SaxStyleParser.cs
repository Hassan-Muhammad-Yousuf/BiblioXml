using System.Xml;

namespace BiblioXml.Core;

public class SaxStyleParser
{
    private const string XmlnsNamespace =
        "http://www.w3.org/2000/xmlns/";

    public void Parse(string xml, ISaxHandler handler)
    {
        using var stringReader = new StringReader(xml);
        Parse(stringReader, handler);
    }

    public void Parse(TextReader input, ISaxHandler handler)
    {
        using var reader =
            XmlReaderFactory.CreateNonValidating(input);

        while (reader.Read())
        {
            switch (reader.NodeType)
            {
                case XmlNodeType.Element:
                        {string namespaceUri = reader.NamespaceURI;
                        string localName = reader.LocalName;
                        bool isEmptyElement = reader.IsEmptyElement;

                        var attributes = ReadAttributes(reader);

                        handler.StartElement(namespaceUri, localName, attributes);

                        if (isEmptyElement)
                        {
                            handler.EndElement(namespaceUri, localName);
                        }
                    break;}

                case XmlNodeType.EndElement:
                    handler.EndElement(reader.NamespaceURI, reader.LocalName);
                    break;

                case XmlNodeType.Text:
                case XmlNodeType.CDATA:
                case XmlNodeType.SignificantWhitespace:
                    handler.Characters(reader.Value);
                    break;
            }
        }
    }

    private static Dictionary<string, string> ReadAttributes(
        XmlReader reader)
    {
        var attributes = new Dictionary<string, string>();

        if (reader.MoveToFirstAttribute())
        {
            do
            {
                if (reader.NamespaceURI != XmlnsNamespace)
                {
                    attributes[reader.LocalName] = reader.Value;
                }
            }
            while (reader.MoveToNextAttribute());

            reader.MoveToElement();
        }

        return attributes;
    }
}