
using BiblioXml.Core;
using Xunit;

namespace BiblioXml.Tests;

public class XsdFixtureTests
{
    public static TheoryData<string> ValidFixtures() =>
        ToTheoryData("data/xsd-fixtures/valid");

    public static TheoryData<string> InvalidFixtures() =>
        ToTheoryData("data/xsd-fixtures/invalid");

    private static TheoryData<string> ToTheoryData(string folder)
    {
        var data = new TheoryData<string>();

        foreach (string path in TestFiles.RelativePathsIn(folder))
        {
            data.Add(path);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(ValidFixtures))]
    public void ValidFixture_PassesXsdValidation(string relativePath)
    {
        string xml = TestFiles.Read(relativePath);
        var validator = new XsdValidator();

        var report = validator.Validate(xml, TestFiles.LibrarySchemas());

        string issues = string.Join(
            Environment.NewLine,
            report.Issues.Select(issue => issue.Message));

        Assert.True(
            report.IsValid,
            $"Expected '{relativePath}' to be valid.{Environment.NewLine}{issues}");
    }

    [Theory]
    [MemberData(nameof(InvalidFixtures))]
    public void InvalidFixture_FailsXsdValidation(string relativePath)
    {
        string xml = TestFiles.Read(relativePath);
        var validator = new XsdValidator();

        var report = validator.Validate(xml, TestFiles.LibrarySchemas());

        Assert.False(report.IsValid,
            $"Expected '{relativePath}' to fail XSD validation.");

        Assert.NotEmpty(report.Issues);

        Assert.All(report.Issues, issue =>
            Assert.True(
                issue.LineNumber > 0,
                $"{relativePath}: issue has no line number. {issue.Message}"));
    }
}
