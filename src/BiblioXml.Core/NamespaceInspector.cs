using System.Xml;
namespace BiblioXml.Core;

public class NamespaceInspector
{
    public IReadOnlyList<ElementInfo> ListElements(string xml)
    {
        var elements = new List<ElementInfo>();
        
        using var stringReader = new StringReader(xml);
        using var reader =
            XmlReaderFactory.CreateNonValidating(stringReader);

        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element)
            {
                elements.Add(new ElementInfo(
                    reader.Prefix,
                    reader.LocalName,
                    reader.NamespaceURI,
                    reader.Depth
                ));
            }
        }
        return elements;
    }
}