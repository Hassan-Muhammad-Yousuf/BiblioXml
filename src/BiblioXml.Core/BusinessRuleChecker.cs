
using System.Xml;

namespace BiblioXml.Core;

public class BusinessRuleChecker
{
    public IReadOnlyList<RuleViolation> Check(string libraryXml)
    {
        var violations = new List<RuleViolation>();

        XmlDocument document = DomLoader.Load(libraryXml);

        XmlElement root = document.DocumentElement
            ?? throw new InvalidOperationException(
                "The document has no root element.");

        // PASS 1: Build a lookup of publication IDs and years.
        var yearById = new Dictionary<string, int>();

        foreach (XmlNode node in root.ChildNodes)
        {
            if (node is not XmlElement publication)
                continue;

            string id = publication.GetAttribute("id");

            string? yearText =
                publication["year", Namespaces.Library]?.InnerText;

            if (!string.IsNullOrWhiteSpace(id)
                && int.TryParse(yearText, out int year))
            {
                yearById[id] = year;
            }
        }

        // PASS 2: Check publication business rules.
        foreach (XmlNode node in root.ChildNodes)
        {
            if (node is not XmlElement publication)
                continue;

            string id = publication.GetAttribute("id");

            // Rule 1: ISBN-13 check digit.
            XmlElement? isbnElement =
                publication["isbn", Namespaces.Library];

            if (isbnElement is not null)
            {
                string isbn = isbnElement.InnerText.Trim();

                if (!Isbn13.IsValid(isbn))
                {
                    violations.Add(new RuleViolation(
                        "isbn-check-digit",
                        id,
                        $"ISBN '{isbn}' has an invalid ISBN-13 check digit."));
                }
            }

            // Rule 2: Citation chronology.
            string? citingYearText =
                publication["year", Namespaces.Library]?.InnerText;

            if (!int.TryParse(citingYearText, out int citingYear))
                continue;

            XmlNodeList citations =
                publication.GetElementsByTagName(
                    "cites",
                    Namespaces.Library);

            foreach (XmlNode citation in citations)
            {
                if (citation is not XmlElement citationElement)
                {continue;}

            string targetId = citationElement.GetAttribute("ref");

                if (yearById.TryGetValue(
                    targetId,
                    out int targetYear)
                    && targetYear > citingYear)
                {
                    violations.Add(new RuleViolation(
                        "citation-chronology",
                        id,
                        $"Publication '{id}' from {citingYear} cites " +
                        $"publication '{targetId}' from {targetYear}."));
                }
            }
        }

        return violations;
    }
}
