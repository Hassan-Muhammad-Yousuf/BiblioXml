using System.Text;
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class LibraryGeneratorTests
{
    [Fact]
    public void Write_GeneratesFiveBooksThatPassXsdAndBusinessRules()
    {
        using var output = new MemoryStream();

        new LibraryGenerator().Write(output, 5);

        string xml = Encoding.UTF8.GetString(output.ToArray());

        // Verify XSD validity.
        var validator = new XsdValidator();

        ValidationReport report = validator.Validate(
            xml,
            TestFiles.LibrarySchemas());

        Assert.True(
            report.IsValid,
            string.Join(
                Environment.NewLine,
                report.Issues.Select(issue => issue.Message)));

        // Verify business rules.
        var checker = new BusinessRuleChecker();

        Assert.Empty(checker.Check(xml));

        // Verify the generated publication count.
        var handler = new StatisticsHandler();

        new SaxStyleParser().Parse(xml, handler);

        Assert.Equal(5, handler.Result.Books);
    }
}