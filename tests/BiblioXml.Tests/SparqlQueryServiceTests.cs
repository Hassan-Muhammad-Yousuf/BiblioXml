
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

    [Fact]
    public void Update_InsertData_AddsTriplesToDataset()
    {
        Graph graph = CreateTestGraph();
        InMemoryDataset dataset = new(graph);

        SparqlQueryService service = new();

        string update = """
            PREFIX bib: <https://example.org/biblioxml/>

            INSERT DATA {
                bib:b2 bib:title "Learning SPARQL" .
                bib:b2 bib:creator "Alex Example" .
            }
            """;

        service.Update(dataset, update);

        Assert.Equal(4, graph.Triples.Count);
    }

    [Fact]
    public void Update_DeleteData_RemovesTriplesFromDataset()
    {
        Graph graph = CreateTestGraph();
        InMemoryDataset dataset = new(graph);

        SparqlQueryService service = new();

        string update = """
            PREFIX bib: <https://example.org/biblioxml/>

            DELETE DATA {
                bib:b1 bib:title "Clean Code" .
            }
            """;

        service.Update(dataset, update);

        Assert.Single(graph.Triples);
    }

    [Fact]
    public void Update_DeleteWhere_RemovesMatchingTriples()
    {
        Graph graph = CreateTestGraph();
        InMemoryDataset dataset = new(graph);

        SparqlQueryService service = new();

        string update = """
            PREFIX bib: <https://example.org/biblioxml/>

            DELETE WHERE {
                bib:b1 bib:creator ?creator .
            }
            """;

        service.Update(dataset, update);

        Assert.Single(graph.Triples);
    }

    [Fact]
    public void Update_InsertWhere_CreatesTriplesFromMatchingData()
    {
        Graph graph = CreateTestGraph();
        InMemoryDataset dataset = new(graph);

        SparqlQueryService service = new();

        string update = """
            PREFIX bib: <https://example.org/biblioxml/>

            INSERT {
                ?book bib:displayLabel ?title .
            }
            WHERE {
                ?book bib:title ?title .
            }
            """;

        service.Update(dataset, update);

        Assert.Equal(3, graph.Triples.Count);
    }

    [Fact]
    public void Update_DeleteInsertWhere_ReplacesMatchingTriple()
    {
        Graph graph = CreateTestGraph();
        InMemoryDataset dataset = new(graph);

        SparqlQueryService service = new();

        string update = """
            PREFIX bib: <https://example.org/biblioxml/>

            DELETE {
                ?book bib:title ?oldTitle .
            }
            INSERT {
                ?book bib:title "Advanced SPARQL" .
            }
            WHERE {
                ?book bib:title ?oldTitle .
            }
            """;

        service.Update(dataset, update);

        Assert.Equal(2, graph.Triples.Count);

        Triple titleTriple = Assert.Single(
            graph.Triples,
            t => t.Predicate.Equals(
                graph.CreateUriNode(
                    UriFactory.Create(
                        "https://example.org/biblioxml/title"))));

        Assert.Equal(
            "Advanced SPARQL",
            ((ILiteralNode)titleTriple.Object).Value);
    }

    [Fact]
    public async Task RemoteQuery_Get_ReturnsResults()
    {
        using HttpClient httpClient = new();

        RemoteSparqlQueryService service = new(
            httpClient,
            new Uri("https://dbpedia.org/sparql"),
            VDS.RDF.HttpMode.Get);

        string query = """
            SELECT ?person
            WHERE {
                ?person a <http://dbpedia.org/ontology/Book> .
            }
            LIMIT 5
            """;

        SparqlResultSet results =
            await service.QueryAsync(query);

        Assert.NotEmpty(results);
    }

    [Fact]
    public async Task RemoteQuery_Post_ReturnsResults()
    {
        using HttpClient httpClient = new();

        RemoteSparqlQueryService service = new(
            httpClient,
            new Uri("https://dbpedia.org/sparql"),
            VDS.RDF.HttpMode.Post);

        string query = """
            SELECT ?person
            WHERE {
                ?person a <http://dbpedia.org/ontology/Book> .
            }
            LIMIT 5
            """;

        SparqlResultSet results =
            await service.QueryAsync(query);

        Assert.NotEmpty(results);
    }
}
