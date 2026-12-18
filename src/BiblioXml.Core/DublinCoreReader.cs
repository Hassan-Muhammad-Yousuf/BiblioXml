using System.Xml;

namespace BiblioXml.Core;

public class DublinCoreReader
{
    public const string DublinCore = 
        "http://purl.org/dc/elements/1.1/";

    public IReadOnlyList<string> GetTitles(string xml)
    {
        var titles = new List<string>();

        using var stringReader = new StringReader(xml);
        using var reader = XmlReader.Create(stringReader);

        while (!reader.EOF)
        {
            if (reader.NodeType == XmlNodeType.Element
                && reader.NamespaceURI == DublinCore
                && reader.LocalName == "title")
            {
                titles.Add(reader.ReadElementContentAsString());
            }
            else
            {
                reader.Read();
            }
        }
        return titles;
    }
}