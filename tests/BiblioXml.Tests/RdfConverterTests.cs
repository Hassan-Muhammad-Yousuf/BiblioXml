
using BiblioXml.Core;
using VDS.RDF;
using Xunit;
using VDS.RDF.Parsing;


namespace BiblioXml.Tests;

public class RdfConverterTests
{
    [Fact]
    public void Convert_AssignsCorrectPublicationTypes()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0">
                <book id="b1" />
                <article id="a1" />
                <thesis id="t1" />
            </library>
            """;

        string filePath = Path.GetTempFileName();

        try
        {
            File.WriteAllText(filePath, xml);

            RdfConverter converter = new();
            Graph graph = converter.Convert(filePath);

            INode rdfType = graph.CreateUriNode(
                new Uri(Namespaces.Rdf + "type"));

            Assert.True(graph.ContainsTriple(new Triple(
                graph.CreateUriNode(new Uri(Namespaces.Bibliography + "b1")),
                rdfType,
                graph.CreateUriNode(new Uri(RdfVocabulary.Book)))));

            Assert.True(graph.ContainsTriple(new Triple(
                graph.CreateUriNode(new Uri(Namespaces.Bibliography + "a1")),
                rdfType,
                graph.CreateUriNode(new Uri(RdfVocabulary.Article)))));

            Assert.True(graph.ContainsTriple(new Triple(
                graph.CreateUriNode(new Uri(Namespaces.Bibliography + "t1")),
                rdfType,
                graph.CreateUriNode(new Uri(RdfVocabulary.Thesis)))));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Convert_AddsDublinCoreTitleAndCreator()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0"
                    xmlns:dc="http://purl.org/dc/elements/1.1/">
                <book id="b1">
                    <dc:title>Clean Code</dc:title>
                    <dc:creator>Robert C. Martin</dc:creator>
                </book>
            </library>
            """;

        string filePath = Path.GetTempFileName();

        try
        {
            File.WriteAllText(filePath, xml);

            RdfConverter converter = new();
            Graph graph = converter.Convert(filePath);

            INode subject = graph.CreateUriNode(
                new Uri(Namespaces.Bibliography + "b1"));

            INode titlePredicate = graph.CreateUriNode(
                new Uri(RdfVocabulary.Title));

            INode creatorPredicate = graph.CreateUriNode(
                new Uri(RdfVocabulary.Creator));

            Assert.True(graph.ContainsTriple(new Triple(
                subject,
                titlePredicate,
                graph.CreateLiteralNode("Clean Code"))));

            Assert.True(graph.ContainsTriple(new Triple(
                subject,
                creatorPredicate,
                graph.CreateLiteralNode("Robert C. Martin"))));
        }
        finally
        {
            File.Delete(filePath);
        }
    }


    [Fact]
    public void Convert_AddsPublicationYearAsIntegerLiteral()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0">
                <book id="b1">
                    <year>2008</year>
                </book>
            </library>
            """;

        string filePath = Path.GetTempFileName();

        try
        {
            File.WriteAllText(filePath, xml);

            RdfConverter converter = new();
            Graph graph = converter.Convert(filePath);

            INode subject = graph.CreateUriNode(
                new Uri(Namespaces.Bibliography + "b1"));

            INode predicate = graph.CreateUriNode(
                new Uri(RdfVocabulary.Year));

            INode expectedValue = graph.CreateLiteralNode(
                "2008",
                new Uri(Namespaces.Xsd + "integer"));
            Assert.True(graph.ContainsTriple(
                new Triple(subject, predicate, expectedValue)));
        }
        finally
        {
            File.Delete(filePath);
        }
    }
    

    [Fact]
    public void Convert_AddsCitationAsResourceRelationship()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0">
                <book id="b1">
                    <cites ref="a1" />
                </book>
                <article id="a1" />
            </library>
            """;

        string filePath = Path.GetTempFileName();

        try
        {
            File.WriteAllText(filePath, xml);

            RdfConverter converter = new();
            Graph graph = converter.Convert(filePath);

            INode subject = graph.CreateUriNode(
                new Uri(Namespaces.Bibliography + "b1"));

            INode predicate = graph.CreateUriNode(
                new Uri(RdfVocabulary.Cites));

            INode target = graph.CreateUriNode(
                new Uri(Namespaces.Bibliography + "a1"));

            Assert.True(graph.ContainsTriple(
                new Triple(subject, predicate, target)));
        }
        finally
        {
            File.Delete(filePath);
        }
    }


    [Fact]
    public void Convert_DeclaresRdfsClassHierarchy()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0">
                <book id="b1" />
            </library>
            """;

        string filePath = Path.GetTempFileName();

        try
        {
            File.WriteAllText(filePath, xml);

            RdfConverter converter = new();
            Graph graph = converter.Convert(filePath);

            INode bookClass = graph.CreateUriNode(
                new Uri(RdfVocabulary.Book));

            INode publicationClass = graph.CreateUriNode(
                new Uri(RdfVocabulary.Publication));

            INode subClassOf = graph.CreateUriNode(
                new Uri(Namespaces.Rdfs + "subClassOf"));

            Assert.True(graph.ContainsTriple(
                new Triple(bookClass, subClassOf, publicationClass)));
        }
        finally
        {
            File.Delete(filePath);
        }
    }


    [Fact]
    public void Convert_DeclaresRdfsPropertyDomainAndRange()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0">
                <book id="b1" />
            </library>
            """;

        string filePath = Path.GetTempFileName();

        try
        {
            File.WriteAllText(filePath, xml);

            RdfConverter converter = new();
            Graph graph = converter.Convert(filePath);

            INode titleProperty = graph.CreateUriNode(
                new Uri(RdfVocabulary.Title));

            INode domainPredicate = graph.CreateUriNode(
                new Uri(Namespaces.Rdfs + "domain"));

            INode rangePredicate = graph.CreateUriNode(
                new Uri(Namespaces.Rdfs + "range"));

            INode publicationClass = graph.CreateUriNode(
                new Uri(RdfVocabulary.Publication));

            INode literalClass = graph.CreateUriNode(
                new Uri(Namespaces.Rdfs + "Literal"));

            Assert.True(graph.ContainsTriple(
                new Triple(titleProperty, domainPredicate, publicationClass)));

            Assert.True(graph.ContainsTriple(
                new Triple(titleProperty, rangePredicate, literalClass)));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

        [Fact]
    public void SaveAsTurtle_WritesReadableRdfGraph()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0"
                    xmlns:dc="http://purl.org/dc/elements/1.1/">
                <book id="b1">
                    <dc:title>Clean Code</dc:title>
                    <year>2008</year>
                </book>
            </library>
            """;

        string xmlPath = Path.GetTempFileName();
        string turtlePath = Path.ChangeExtension(
            Path.GetTempFileName(), ".ttl");

        try
        {
            File.WriteAllText(xmlPath, xml);

            RdfConverter converter = new();
            Graph originalGraph = converter.Convert(xmlPath);

            converter.SaveAsTurtle(originalGraph, turtlePath);

            Graph parsedGraph = new();
            TurtleParser parser = new();
            parser.Load(parsedGraph, turtlePath);

            Assert.Equal(
                originalGraph.Triples.Count,
                parsedGraph.Triples.Count);

            Assert.Contains(
                parsedGraph.Triples,
                triple => triple.Predicate.Equals(
                    parsedGraph.CreateUriNode(new Uri(RdfVocabulary.Title)))
                    && triple.Object.Equals(
                        parsedGraph.CreateLiteralNode("Clean Code")));
        }
        finally
        {
            File.Delete(xmlPath);
            File.Delete(turtlePath);
        }
    }

    [Fact]
    public void SaveAsRdfXml_WritesReadableRdfGraph()
    {
        string xml = """
            <library xmlns="urn:biblioxml:library:1.0"
                    xmlns:dc="http://purl.org/dc/elements/1.1/">
                <book id="b1">
                    <dc:title>Clean Code</dc:title>
                    <year>2008</year>
                </book>
            </library>
            """;

        string xmlPath = Path.GetTempFileName();
        string rdfXmlPath = Path.ChangeExtension(
            Path.GetTempFileName(), ".rdf");

        try
        {
            File.WriteAllText(xmlPath, xml);

            RdfConverter converter = new();
            Graph originalGraph = converter.Convert(xmlPath);

            converter.SaveAsRdfXml(originalGraph, rdfXmlPath);

            Graph parsedGraph = new();
            RdfXmlParser parser = new();
            parser.Load(parsedGraph, rdfXmlPath);

            Assert.Equal(
                originalGraph.Triples.Count,
                parsedGraph.Triples.Count);

            Assert.Contains(
                parsedGraph.Triples,
                triple => triple.Predicate.Equals(
                    parsedGraph.CreateUriNode(new Uri(RdfVocabulary.Title)))
                    && triple.Object.Equals(
                        parsedGraph.CreateLiteralNode("Clean Code")));
        }
        finally
        {
            File.Delete(xmlPath);
            File.Delete(rdfXmlPath);
        }
    }
}
