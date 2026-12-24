
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class BusinessRuleCheckerTests
{
    private readonly BusinessRuleChecker _checker = new();

    public static IEnumerable<object[]> ValidLibraryFiles()
    {
        yield return new object[] { "data/library.xml" };

        foreach (string path in TestFiles.RelativePathsIn(
            "data/xsd-fixtures/valid"))
        {
            yield return new object[] { path };
        }
    }

    [Theory]
    [MemberData(nameof(ValidLibraryFiles))]
    public void ValidLibraryFiles_HaveNoBusinessRuleViolations(
        string path)
    {
        string xml = TestFiles.Read(path);

        IReadOnlyList<RuleViolation> violations =
            _checker.Check(xml);

        Assert.Empty(violations);
    }

    public static TheoryData<string, string> InvalidRuleFixtures => new()
    {
        {
            "data/rule-fixtures/invalid/isbn-bad-check-digit.xml",
            "isbn-check-digit"
        },
        {
            "data/rule-fixtures/invalid/book-cites-later-book.xml",
            "citation-chronology"
        },
        {
            "data/rule-fixtures/invalid/article-cites-later-thesis.xml",
            "citation-chronology"
        }
    };

    [Theory]
    [MemberData(nameof(InvalidRuleFixtures))]
    public void RuleFixtures_AreXsdValidButHaveBusinessRuleViolations(
        string path,
        string expectedRule)
    {
        string xml = TestFiles.Read(path);

        var validator = new XsdValidator();

        ValidationReport xsdReport = validator.Validate(
            xml,
            TestFiles.LibrarySchemas());

        Assert.True(
            xsdReport.IsValid,
            string.Join(
                Environment.NewLine,
                xsdReport.Issues.Select(issue => issue.Message)));

        IReadOnlyList<RuleViolation> violations =
            _checker.Check(xml);

        Assert.NotEmpty(violations);
        Assert.Contains(
            violations,
            violation => violation.Rule == expectedRule);
    }
}
