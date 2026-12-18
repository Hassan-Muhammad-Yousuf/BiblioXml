
using System.Xml;

namespace BiblioXml.Core;

public class WellFormednessChecker
{
    public WellFormednessResult Check(string xml)
    {
        try
        {
            using var stringReader = new StringReader(xml);
            using var reader =
                XmlReaderFactory.CreateNonValidating(stringReader);

            while (reader.Read())
            {
                // Read through entire xml doc
            }

            return new WellFormednessResult(
                true,
                null,
                0,
                0
            );
        }
        catch (XmlException ex)
        {
            return new WellFormednessResult(
                false,
                ex.Message,
                ex.LineNumber,
                ex.LinePosition
            );
        }
    }
}
