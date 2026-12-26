
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class XsltLabTests
{
    [Fact]
    public void Anschrift_KeepsAddressFieldsAndHidesTheRest()
    {
        string xml = TestFiles.Read("examples/xslt/person.xml");
        string stylesheet = TestFiles.Read("examples/xslt/anschrift.xsl");

        string result = new XsltTransformer().Transform(xml, stylesheet);

        Assert.Contains("<Ort>Chemnitz</Ort>", result);
        Assert.DoesNotContain("PW", result);
        Assert.DoesNotContain("pass123", result);
        Assert.Contains("encoding=\"utf-8\"", result);
        Assert.DoesNotContain("utf-16", result);
    }

    [Fact]
    public void EmptyStylesheet_OutputsSensitiveText()
    {
        string xml = TestFiles.Read("examples/xslt/person.xml");
        string stylesheet = TestFiles.Read("examples/xslt/empty.xsl");

        string result = new XsltTransformer().Transform(xml, stylesheet);

        Assert.Contains("Peter", result);
        Assert.Contains("pass123", result);
        Assert.Contains("p@ter.com", result);
    }

    [Fact]
    public void ValueOfFirst_OutputsFirstAnimalAndCountsAllAnimals()
    {
        string xml = TestFiles.Read("examples/xslt/zoo.xml");
        string stylesheet = TestFiles.Read("examples/xslt/valueof-first.xsl");

        string result = new XsltTransformer().Transform(xml, stylesheet);

        Assert.Contains("Pferd", result);
        Assert.Contains("Names: Blacky Zewa Knut Lisa BigKing", result);
        Assert.Contains("Count: 5", result);
    }

    [Fact]
    public void SortText_DistinguishesTextAndNumericSorting()
    {
        string xml = TestFiles.Read("examples/xslt/numbers.xml");
        string stylesheet = TestFiles.Read("examples/xslt/sort-text.xsl");

        string result = new XsltTransformer().Transform(xml, stylesheet);

        Assert.Contains("10 100 2 9", result);
        Assert.Contains("2 9 10 100", result);
    }

    [Fact]
    public void ZooNames_SortsAnimalsAndMarksSickBayAnimals()
    {
        string xml = TestFiles.Read("examples/xslt/zoo.xml");
        string stylesheet = TestFiles.Read("examples/xslt/zoo-names.xsl");

        string result = new XsltTransformer().Transform(xml, stylesheet);

        Assert.Contains("Animals: 5", result);
        Assert.Contains("BigKing (Löwe)", result);
        Assert.Contains("Blacky (Pferd) [sick bay]", result);
        Assert.Contains("Knut (Eisbär)", result);
        Assert.Contains("Lisa (Eisbär)", result);
        Assert.Contains("Zewa (Katze) [sick bay]", result);

        Assert.True(
            result.IndexOf("BigKing", StringComparison.Ordinal)
            < result.IndexOf("Blacky", StringComparison.Ordinal));

        Assert.True(
            result.IndexOf("Blacky", StringComparison.Ordinal)
            < result.IndexOf("Knut", StringComparison.Ordinal));

        Assert.True(
            result.IndexOf("Knut", StringComparison.Ordinal)
            < result.IndexOf("Lisa", StringComparison.Ordinal));

        Assert.True(
            result.IndexOf("Lisa", StringComparison.Ordinal)
            < result.IndexOf("Zewa", StringComparison.Ordinal));
    }
}
