using BiblioXml.Core;

namespace BiblioXml.Tests;

public class XPathCookbookTests
{
    private static string Library =>
        TestFiles.Read("data/library.xml");

    private static string Sample =>
        TestFiles.Read("examples/xpath/sample-library.xml");

    private static string Run(
        string expression,
        string? xml = null)
    {
        XPathResult result =
            new XPathEvaluator().Evaluate(
                xml ?? Library,
                expression);

        return result.Kind == XPathResultKind.NodeSet
            ? string.Join(
                " | ",
                result.Nodes.Select(node => node.Value))
            : result.Scalar!;
    }

    [Theory]
    [InlineData("//dc:title",
        "Clean Code | Post Corona | Hyperfocus | Pride & Prejudice | A Relational Model of Data for Large Shared Data Banks | A Symbolic Analysis of Relay and Switching Circuits")]
    [InlineData("//lib:thesis/dc:creator", "Claude E. Shannon")]
    [InlineData("//@id", "b1 | b2 | b3 | b4 | a1 | t1")]
    [InlineData("count(//lib:cites)", "2")]
    [InlineData("/lib:library/*[3]/dc:title", "Hyperfocus")]
    [InlineData("(//lib:book | //lib:article | //lib:thesis)[last()]/dc:title",
        "A Symbolic Analysis of Relay and Switching Circuits")]
    [InlineData("//lib:book[lib:year > 2000]/dc:title",
        "Clean Code | Post Corona | Hyperfocus")]
    [InlineData("//lib:book[not(lib:cites)]/dc:title | //lib:article[not(lib:cites)]/dc:title | //lib:thesis[not(lib:cites)]/dc:title",
        "Hyperfocus | Pride & Prejudice | A Relational Model of Data for Large Shared Data Banks | A Symbolic Analysis of Relay and Switching Circuits")]
    [InlineData("//lib:cites[@ref='a1']/../@id", "b1")]
    [InlineData("//lib:article/lib:doi", "10.1145/362384.362685")]
    [InlineData("//lib:thesis[lib:degree='master']/dc:title",
        "A Symbolic Analysis of Relay and Switching Circuits")]
    [InlineData("//lib:book[@id='b2']/following-sibling::*[1]/dc:title",
        "Hyperfocus")]
    [InlineData("//lib:article[1]/preceding-sibling::*/@id",
        "b1 | b2 | b3 | b4")]
    [InlineData("concat(name(//lib:year[.='1937']/..), ' | ', name(//lib:year[.='1937']/../..))",
        "thesis | library")]
    [InlineData("//*[@id = //lib:book[@id='b1']/lib:cites/@ref]/dc:title",
        "A Relational Model of Data for Large Shared Data Banks")]
    [InlineData("count(//lib:book | //lib:article | //lib:thesis)", "6")]
    [InlineData("sum(//lib:year) div count(//lib:year)", "1961")]
    [InlineData("//dc:title[starts-with(., 'A')]",
        "A Relational Model of Data for Large Shared Data Banks | A Symbolic Analysis of Relay and Switching Circuits")]
    [InlineData("//dc:title[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'code')]",
        "Clean Code")]
    [InlineData("//lib:year[not(. > //lib:year)]", "1813")]
    [InlineData("concat(//lib:book[1]/dc:title, ' (', //lib:book[1]/lib:year, ')')",
        "Clean Code (2008)")]
    [InlineData("boolean(//lib:thesis[lib:degree='doctorate'])", "false")]
    public void Cookbook_Query_ReturnsExpectedValue(
        string expression,
        string expected)
    {
        Assert.Equal(expected, Run(expression));
    }

    [Fact]
    public void Cookbook_MultipleCreators_UsesSampleLibrary()
    {
        Assert.Equal(
            "Stories by O'Brien",
            Run(
                "//lib:book[count(dc:creator) > 1]/dc:title",
                Sample));
    }

    [Fact]
    public void Cookbook_AncestorAxis_ReturnsPublicationAndLibrary()
    {
        var result = new XPathEvaluator().Evaluate(
            Library,
            "//lib:year[.='1937']/ancestor::*");

        Assert.Equal(
            new[] { "library", "thesis" },
            result.Nodes.Select(node => node.Name));
    }
}