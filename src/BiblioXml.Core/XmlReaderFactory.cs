
using System.Xml;

namespace BiblioXml.Core;

internal static class XmlReaderFactory
{
    public static XmlReader CreateNonValidating(TextReader input)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Ignore
        };

        return XmlReader.Create(input, settings);
    }
}
