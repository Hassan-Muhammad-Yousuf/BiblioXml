using VDS.RDF.Query;
using VDS.RDF;

namespace BiblioXml.Core;

/// <summary>
/// Executes SPARQL queries against a remote HTTP endpoint.
/// </summary>
public class RemoteSparqlQueryService
{
    private readonly SparqlQueryClient _client;

    public RemoteSparqlQueryService(
        HttpClient httpClient,
        Uri endpoint,
        HttpMode httpMode)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(endpoint);

        _client = new SparqlQueryClient(httpClient, endpoint)
        {
            HttpMode = httpMode,
            ResultsAcceptHeader = "application/sparql-results+json"
        };
    }

    public Task<SparqlResultSet> QueryAsync(
        string queryText,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(queryText);

        return _client.QueryWithResultSetAsync(
            queryText,
            cancellationToken);
    }
}