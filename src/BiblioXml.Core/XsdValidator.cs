using System.Xml;
using System.Xml.Schema;

namespace BiblioXml.Core;

        /// <summary>
        /// Validates an XML document against the supplied XML schemas.
        /// </summary>
        /// <param name="xml">The XML document to validate.</param>
        /// <param name="schemaTexts">The schema definitions supplied as strings.</param>
        /// <returns>A report containing any validation issues.</returns>
        /// <exception cref="XmlSchemaException">
        /// Thrown when one or more supplied schemas are invalid.
        /// </exception>
public class XsdValidator
{
    public ValidationReport Validate(string xml, IEnumerable<string> schemaTexts)
    {
        var issues = new List<ValidationIssue>();

        var schemaSet = new XmlSchemaSet();

        foreach (var schemaText in schemaTexts)
        {
            using var schemaStringReader = new StringReader(schemaText);
            using var schemaReader = XmlReader.Create(schemaStringReader);
            schemaSet.Add(null, schemaReader);
        }

        schemaSet.Compile();

        var settings = new XmlReaderSettings
        {
            ValidationType = ValidationType.Schema,
            Schemas = schemaSet,
            DtdProcessing = DtdProcessing.Ignore
        };

        settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;

        settings.ValidationEventHandler += (sender, e) =>
        {
            issues.Add(new ValidationIssue(
                e.Message,
                e.Exception.LineNumber,
                e.Exception.LinePosition));
        };
        
        try
        {
            using var xmlStringReader = new StringReader(xml);
            using var xmlReader = XmlReader.Create(xmlStringReader, settings);

            while (xmlReader.Read())
            {
                // Reading triggers validation.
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