using VDS.RDF;
using VDS.RDF.Query;
using VDS.RDF.Query.Datasets;
using VDS.RDF.Parsing;
using VDS.RDF.Update;

namespace BiblioXml.Core;

/// <summary>
/// Executes SPARQL queries against an RDF graph.
/// </summary>
public class SparqlQueryService
{
    /// <summary>
    /// Executes a SPARQL query against the supplied RDF graph.
    /// </summary>
    /// <param name="graph">The RDF graph to query.</param>
    /// <param name="queryText">The SPARQL query text.</param>
    /// <returns>
    /// A SparqlResultSet for SELECT and ASK queries,
    /// or a Graph for CONSTRUCT and DESCRIBE queries.
    /// </returns>
    public object Execute(Graph graph, string queryText)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentException.ThrowIfNullOrWhiteSpace(queryText);

        SparqlQueryParser parser = new();

        SparqlQuery query = parser.ParseFromString(queryText);

        InMemoryDataset dataset = new(graph);

        LeviathanQueryProcessor processor = new(dataset);

        return processor.ProcessQuery(query);
    }

        /// <summary>
    /// Executes a SPARQL query against an RDF dataset,
    /// including its named graphs.
    /// </summary>
    public object Execute(InMemoryDataset dataset, string queryText)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        ArgumentException.ThrowIfNullOrWhiteSpace(queryText);

        SparqlQueryParser parser = new();

        SparqlQuery query = parser.ParseFromString(queryText);

        LeviathanQueryProcessor processor = new(dataset);

        return processor.ProcessQuery(query);
    }

    /// <summary>
    /// Executes SPARQL Update commands against an RDF dataset.
    /// </summary>
    public void Update(InMemoryDataset dataset, string updateText)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        ArgumentException.ThrowIfNullOrWhiteSpace(updateText);

        SparqlUpdateParser parser = new();
        SparqlUpdateCommandSet commands =
            parser.ParseFromString(updateText);

        LeviathanUpdateProcessor processor = new(dataset, null);
        processor.ProcessCommandSet(commands);
    }

}

