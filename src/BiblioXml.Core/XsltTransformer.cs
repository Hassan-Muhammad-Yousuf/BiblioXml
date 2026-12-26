
using System.Text;
using System.Xml;
using System.Xml.Xsl;

namespace BiblioXml.Core;

public class XsltTransformer
{
    public string Transform(
        string xml,
        string stylesheet,
        IReadOnlyDictionary<string, string>? parameters = null)
    {
        var xslt = new XslCompiledTransform();

        using (var stylesheetReader = XmlReaderFactory.CreateNonValidating(
            new StringReader(stylesheet)))
        {
            xslt.Load(
                stylesheetReader,
                XsltSettings.Default,
                null);
        }

        var arguments = new XsltArgumentList();

        if (parameters is not null)
        {
            foreach (var parameter in parameters)
            {
                arguments.AddParam(parameter.Key, "", parameter.Value);
            }
        }

        XmlWriterSettings settings =
            xslt.OutputSettings?.Clone() ?? new XmlWriterSettings();
        settings.Encoding = new UTF8Encoding(false);

        using var stream = new MemoryStream();

        using (var inputReader = XmlReaderFactory.CreateNonValidating(
            new StringReader(xml)))
        using (var writer = XmlWriter.Create(stream, settings))
        {
            xslt.Transform(inputReader, arguments, writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
