
using System.Xml.XPath;
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class XPathEvaluatorTests
{
    private static string Sample =>
        TestFiles.Read("examples/xpath/sample-library.xml");

    [Fact]
    public void SampleLibrary_IsXsdValidAndRuleClean()
    {
        var validator = new XsdValidator();

        var report = validator.Validate(
            Sample,
            TestFiles.LibrarySchemas());

        Assert.True(
            report.IsValid,
            string.Join(
                Environment.NewLine,
                report.Issues.Select(issue => issue.Message)));

        var violations = new BusinessRuleChecker().Check(Sample);

        Assert.Empty(violations);
    }

    [Fact]
    public void Evaluate_CountOfBooks_ReturnsNumber()
    {
        XPathResult result =
            new XPathEvaluator().Evaluate(
                Sample,
                "count(//lib:book)");

        Assert.Equal(XPathResultKind.Number, result.Kind);
        Assert.Equal("3", result.Scalar);
    }

    [Fact]
    public void Evaluate_BookTitles_ReturnsNodeSet()
    {
        XPathResult result =
            new XPathEvaluator().Evaluate(
                Sample,
                "//lib:book/dc:title");

        Assert.Equal(XPathResultKind.NodeSet, result.Kind);
        Assert.Equal(3, result.Nodes.Count);

        Assert.Equal(
            new[]
            {
                "Clean Code",
                "Pride & Prejudice",
                "Stories by O'Brien"
            },
            result.Nodes.Select(node => node.Value));
    }

    [Fact]
    public void Evaluate_ConcatExpression_ReturnsString()
    {
        XPathResult result =
            new XPathEvaluator().Evaluate(
                Sample,
                "concat(//lib:book[1]/dc:title, ' (', //lib:book[1]/lib:year, ')')");

        Assert.Equal(XPathResultKind.String, result.Kind);
        Assert.Equal("Clean Code (2008)", result.Scalar);
    }

    [Fact]
    public void Evaluate_BooleanExpression_ReturnsBoolean()
    {
        XPathResult result =
            new XPathEvaluator().Evaluate(
                Sample,
                "boolean(//lib:thesis[lib:degree='doctorate'])");

        Assert.Equal(XPathResultKind.Boolean, result.Kind);
        Assert.Equal("false", result.Scalar);
    }

    [Fact]
    public void Evaluate_DefaultNamespaceRequiresPrefix()
    {
        var evaluator = new XPathEvaluator();

        XPathResult withoutPrefix =
            evaluator.Evaluate(Sample, "//book");

        XPathResult withPrefix =
            evaluator.Evaluate(Sample, "//lib:book");

        Assert.Empty(withoutPrefix.Nodes);
        Assert.Equal(3, withPrefix.Nodes.Count);
    }

    [Fact]
    public void Evaluate_ExtraNamespacePrefix_Works()
    {
        var evaluator = new XPathEvaluator();

        var extraNamespaces =
            new Dictionary<string, string>
            {
                ["x"] = Namespaces.Library
            };

        XPathResult result =
            evaluator.Evaluate(
                Sample,
                "count(//x:book)",
                extraNamespaces);

        Assert.Equal(XPathResultKind.Number, result.Kind);
        Assert.Equal("3", result.Scalar);
    }

    [Fact]
    public void Evaluate_InvalidSyntax_ThrowsXPathException()
    {
        Assert.Throws<XPathException>(
            () => new XPathEvaluator().Evaluate(
                Sample,
                "//*["));
    }

    [Fact]
    public void Evaluate_UnboundPrefix_ThrowsXPathException()
    {
        Assert.Throws<XPathException>(
            () => new XPathEvaluator().Evaluate(
                Sample,
                "//y:book"));
    }

    [Fact]
    public void Evaluate_XPath2Function_ThrowsXPathException()
    {
        Assert.Throws<XPathException>(
            () => new XPathEvaluator().Evaluate(
                Sample,
                "lower-case('ABC')"));
    }

    [Fact]
    public void Evaluate_Number_UsesInvariantCulture()
    {
        XPathResult result =
            new XPathEvaluator().Evaluate(
                Sample,
                "sum(//lib:year) div count(//lib:year)");

        Assert.Equal(XPathResultKind.Number, result.Kind);
        Assert.Equal("1945.8", result.Scalar);
    }

    [Fact]
    public void Evaluate_DistinguishesElementExistenceFromAttributeExistence()
    {
        const string xml = """
            <a>
                <c/>
            </a>
            """;

        var evaluator = new XPathEvaluator();

        var elementExists = evaluator.Evaluate(xml, "boolean(/a[c])");
        var attributeExists = evaluator.Evaluate(xml, "boolean(/a[c/@r])");

        Assert.Equal("true", elementExists.Scalar);
        Assert.Equal("false", attributeExists.Scalar);
    }
}
