
using System.Xml;

namespace BiblioXml.Core;

public class DtdValidator
{
    public ValidationReport Validate(string xml, string? baseUri = null)
    {
        var issues = new List<ValidationIssue>();

        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Parse,
            ValidationType = ValidationType.DTD
        };

        if (baseUri is not null)
        {
            settings.XmlResolver = new XmlUrlResolver();
        }

        settings.ValidationEventHandler += (sender, e) =>
        {
            issues.Add(new ValidationIssue(
                e.Message,
                e.Exception.LineNumber,
                e.Exception.LinePosition));
        };

        try
        {
            using var stringReader = new StringReader(xml);

            using var reader = baseUri is null
                ? XmlReader.Create(stringReader, settings)
                : XmlReader.Create(stringReader, settings, baseUri);

            while (reader.Read())
            {
            }
        }
        catch (XmlException ex)
        {
            issues.Add(new ValidationIssue(
                ex.Message,
                ex.LineNumber,
                ex.LinePosition));
        }

        return new ValidationReport(issues);
    }
}
