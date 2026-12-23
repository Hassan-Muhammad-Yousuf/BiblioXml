
using BiblioXml.Core;
using Xunit;

namespace BiblioXml.Tests;

public class XsiTypeLabTests
{
    [Theory]
    [InlineData("examples/xsi-type/plain.xml", true)]
    [InlineData("examples/xsi-type/subtype.xml", true)]
    [InlineData("examples/xsi-type/subtype-prefixed.xml", true)]
    [InlineData("examples/xsi-type/missing-xsi-type.xml", false)]
    [InlineData("examples/xsi-type/incomplete-subtype.xml", false)]
    [InlineData("examples/xsi-type/unrelated-type.xml", false)]
    public void Fixture_MatchesExpectedValidity(
        string relativePath,
        bool expectedValid)
    {
        string xml = TestFiles.Read(relativePath);
        string schema = TestFiles.Read("examples/xsi-type/substitution.xsd");

        var report = new XsdValidator().Validate(xml, [schema]);

        Assert.Equal(expectedValid, report.IsValid);

        if (!expectedValid)
        {
            Assert.NotEmpty(report.Issues);
        }
    }
}
