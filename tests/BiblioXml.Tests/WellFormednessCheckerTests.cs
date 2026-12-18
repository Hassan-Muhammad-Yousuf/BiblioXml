using BiblioXml.Core;
using Xunit;

public class WellFormednessCheckerTests
{
    [Fact]
    public void Check_SingleRootElement_IsWellFormed()
    {
        var checker = new WellFormednessChecker();

        var result = checker.Check("<library/>");

        Assert.True(result.IsWellFormed);
    }
}