namespace BiblioXml.Core;

public static class Namespaces
{
    // Existing XML namespaces
    public const string Library = "urn:biblioxml:library:1.0";
    public const string DublinCore = "http://purl.org/dc/elements/1.1/";

    // RDF and RDFS vocabulary namespaces
    public const string Rdf = "http://www.w3.org/1999/02/22-rdf-syntax-ns#";
    public const string Rdfs = "http://www.w3.org/2000/01/rdf-schema#";

    // XML Schema datatypes used by RDF literals
    public const string Xsd = "http://www.w3.org/2001/XMLSchema#";

    // Base namespace for BiblioXml's RDF vocabulary and resources
    public const string Bibliography = "https://example.org/biblioxml/";
}