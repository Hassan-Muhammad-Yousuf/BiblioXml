
using BiblioXml.Core;
using VDS.RDF;
using VDS.RDF.Query;
using Xunit;
using VDS.RDF.Query.Datasets;
namespace BiblioXml.Tests;

public class SparqlQueryServiceTests
{
    private static Graph CreateTestGraph()
    {
        Graph graph = new();

        INode book = graph.CreateUriNode(
            new Uri(Namespaces.Bibliography + "b1"));

        INode title = graph.CreateUriNode(
            new Uri(RdfVocabulary.Title));

        INode creator = graph.CreateUriNode(
            new Uri(RdfVocabulary.Creator));

        graph.Assert(
            book,
            title,
            graph.CreateLiteralNode("Clean Code"));

        graph.Assert(
            book,
            creator,
            graph.CreateLiteralNode("Robert C. Martin"));

        return graph;
    }

    [Fact]
    public void Execute_Select_ReturnsMatchingResults()
    {
        Graph graph = CreateTestGraph();
        SparqlQueryService service = new();

        string query = $$"""
            PREFIX bib: <{{Namespaces.Bibliography}}>

            SELECT ?title
            WHERE {
                ?publication bib:title ?title .
            }
            """;

        object result = service.Execute(graph, query);

        SparqlResultSet results = Assert.IsType<SparqlResultSet>(result);

        Assert.Single(results);
        Assert.Equal(
            "Clean Code",
            ((ILiteralNode)results[0]["title"]).Value);
    }

    [Fact]
    public void Execute_Ask_ReturnsTrueWhenPatternMatches()
    {
        Graph graph = CreateTestGraph();
        SparqlQueryService service = new();

        string query = $$"""
            PREFIX bib: <{{Namespaces.Bibliography}}>

            ASK {
                ?publication bib:title "Clean Code" .
            }
            """;

        object result = service.Execute(graph, query);

        SparqlResultSet results = Assert.IsType<SparqlResultSet>(result);

        Assert.True(results.Result);
    }

    [Fact]
    public void Execute_Construct_ReturnsConstructedGraph()
    {
        Graph graph = CreateTestGraph();
        SparqlQueryService service = new();

        string query = $$"""
            PREFIX bib: <{{Namespaces.Bibliography}}>

            CONSTRUCT {
                ?publication bib:displayLabel ?title .
            }
            WHERE {
                ?publication bib:title ?title .
            }
            """;

        object result = service.Execute(graph, query);

        Graph constructedGraph = Assert.IsType<Graph>(result);
        Assert.Equal(2, graph.Triples.Count);
        Assert.Single(constructedGraph.Triples);

        Assert.Contains(
            constructedGraph.Triples,
            triple => triple.Predicate.Equals(
                constructedGraph.CreateUriNode(
                    new Uri(Namespaces.Bibliography + "displayLabel")))
            && triple.Object.Equals(
                constructedGraph.CreateLiteralNode("Clean Code")));
    }

    [Fact]
    public void Execute_Describe_ReturnsGraph()
    {
        Graph graph = CreateTestGraph();
        SparqlQueryService service = new();

        string query = $$"""
            PREFIX bib: <{{Namespaces.Bibliography}}>

            DESCRIBE bib:b1
            """;

        object result = service.Execute(graph, query);

        Assert.IsType<Graph>(result);
    }

    [Fact]
    public void Execute_DatasetQueriesNamedGraph()
    {
        Graph defaultGraph = new();

        Graph namedGraph = new(
            new Uri("https://example.org/graphs/library"));

        foreach (Triple triple in CreateTestGraph().Triples)
        {
            namedGraph.Assert(triple);
        }

        InMemoryDataset dataset = new(defaultGraph);
        dataset.AddGraph(namedGraph);

        SparqlQueryService service = new();

        string query = """
            PREFIX bib: <https://example.org/biblioxml/>

            SELECT ?graph ?title
            FROM NAMED <https://example.org/graphs/library>
            WHERE {
                GRAPH ?graph {
                    ?publication bib:title ?title .
                }
            }
            """;

        object result = service.Execute(dataset, query);

        SparqlResultSet results =
            Assert.IsType<SparqlResultSet>(result);

        Assert.Single(results);

        Assert.Equal(
            "https://example.org/graphs/library",
            results[0]["graph"].ToString());

        Assert.Equal(
            "Clean Code",
            ((ILiteralNode)results[0]["title"]).Value);
    }
}
