using System.Xml.Linq;
namespace BiblioXml.Core;
using VDS.RDF;
using VDS.RDF.Writing;
using System.Globalization;


/// <summary>
/// Converts BiblioXml library XML documents into RDF graphs.
/// </summary>
public class RdfConverter
{
    private static readonly XNamespace LibraryNamespace =
        Namespaces.Library;
    private static readonly string ResourceNamespace =
    Namespaces.Bibliography;
    /// <summary>
    /// Converts a library XML document into an RDF graph.
    /// </summary>
    
    public Graph Convert(string xmlFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(xmlFilePath);

        XDocument document = XDocument.Load(xmlFilePath);

        Graph graph = new();
        // Add the RDFS vocabulary.
        AddRdfsClasses(graph);
        AddRdfsClassHierarchy(graph);
        AddRdfsProperties(graph);

        XElement root = document.Root
            ?? throw new InvalidOperationException(
                "The XML document has no root element.");

        foreach (XElement publication in root.Elements())
        {
            INode subject = CreatePublicationResource(
                graph,
                publication);

            string publicationType = GetPublicationType(publication);

            AddPublicationType(
                graph,
                subject,
                publicationType);

            AddDublinCoreProperties(
                graph,
                subject,
                publication);

            AddPublicationYear(
                graph,
                subject,
                publication);
            AddIsbn(
                graph, 
                subject, 
                publication);

            AddSpecificProperties(
                graph, 
                subject, 
                publication);

            AddCitation(graph, 
            subject, 
            publication);
        }

        return graph;
    }

    private static INode CreatePublicationResource(
        Graph graph,
        XElement publication)
    {
        string? id = (string?)publication.Attribute("id");

        if (string.IsNullOrWhiteSpace(id))
        {
            throw new InvalidOperationException(
                $"The {publication.Name.LocalName} element has no id attribute.");
        }

        return graph.CreateUriNode(
            new Uri(ResourceNamespace + id));
    }


    private static void AddPublicationType(
        Graph graph,
        INode subject,
        string publicationType)
    {
        INode rdfType = graph.CreateUriNode(
            new Uri(Namespaces.Rdf + "type"));

        INode typeObject = graph.CreateUriNode(
            new Uri(Namespaces.Bibliography + publicationType));

        graph.Assert(subject, rdfType, typeObject);
    }


    private static string GetPublicationType(XElement publication)
    {
        return publication.Name.LocalName switch
        {
            "book" => "Book",
            "article" => "Article",
            "thesis" => "Thesis",

            _ => throw new InvalidOperationException(
                $"Unsupported publication type: {publication.Name.LocalName}")
        };
    }

    private static void AddLiteralProperty(
        Graph graph,
        INode subject,
        string propertyName,
        string value)
    {
        INode predicate = graph.CreateUriNode(
            new Uri(Namespaces.Bibliography + propertyName));

        INode literal = graph.CreateLiteralNode(value);

        graph.Assert(subject, predicate, literal);
    }

    private static void AddDublinCoreProperties(
        Graph graph,
        INode subject,
        XElement publication)
    {
        XNamespace dc = Namespaces.DublinCore;

        string? title = (string?)publication.Element(dc + "title");

        if (!string.IsNullOrWhiteSpace(title))
        {
            AddLiteralProperty(graph, subject, "title", title);
        }

        string? creator = (string?)publication.Element(dc + "creator");

        if (!string.IsNullOrWhiteSpace(creator))
        {
            AddLiteralProperty(graph, subject, "creator", creator);
        }
    }


    private static void AddPublicationYear(
        Graph graph,
        INode subject,
        XElement publication)
    {
        string? yearText = (string?)publication.Element(
            LibraryNamespace + "year");

        if (string.IsNullOrWhiteSpace(yearText))
        {
            return;
        }

        if (!int.TryParse(
            yearText,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out int year))
        {
            throw new InvalidOperationException(
                $"Invalid publication year: {yearText}");
        }

        INode predicate = graph.CreateUriNode(
            new Uri(RdfVocabulary.Year));

        INode literal = graph.CreateLiteralNode(
            year.ToString(CultureInfo.InvariantCulture),
            new Uri(Namespaces.Xsd + "integer"));

        graph.Assert(subject, predicate, literal);
    }
    private static void AddIsbn(
        Graph graph,
        INode subject,
        XElement publication)
    {
        string? isbn = (string?)publication.Element(
            LibraryNamespace + "isbn");

        if (!string.IsNullOrWhiteSpace(isbn))
        {
            AddLiteralProperty(
                graph,
                subject,
                "isbn",
                isbn);
        }
    }

    private static void AddSpecificProperties(
        Graph graph,
        INode subject,
        XElement publication)
    {
        string[] propertyNames =
        [
            "journal",
            "doi",
            "university",
            "degree"
        ];

        foreach (string propertyName in propertyNames)
        {
            string? value = (string?)publication.Element(
                LibraryNamespace + propertyName);

            if (!string.IsNullOrWhiteSpace(value))
            {
                AddLiteralProperty(
                    graph,
                    subject,
                    propertyName,
                    value);
            }
        }
    }
    private static void AddCitation(
        Graph graph,
        INode subject,
        XElement publication)
    {
        foreach (XElement citation in publication.Elements(
            LibraryNamespace + "cites"))
        {
            string? referenceId = (string?)citation.Attribute("ref");

            if (string.IsNullOrWhiteSpace(referenceId))
            {
                continue;
            }

            INode predicate = graph.CreateUriNode(
                new Uri(RdfVocabulary.Cites));

            INode target = graph.CreateUriNode(
                new Uri(ResourceNamespace + referenceId));

            graph.Assert(subject, predicate, target);
        }
    }


    private static void AddRdfsClasses(Graph graph)
    {
        INode rdfType = graph.CreateUriNode(
            new Uri(Namespaces.Rdf + "type"));

        INode rdfsClass = graph.CreateUriNode(
            new Uri(Namespaces.Rdfs + "Class"));

        string[] classes =
        [
            RdfVocabulary.Publication,
            RdfVocabulary.Book,
            RdfVocabulary.Article,
            RdfVocabulary.Thesis
        ];

        foreach (string classUri in classes)
        {
            INode classNode = graph.CreateUriNode(
                new Uri(classUri));

            graph.Assert(classNode, rdfType, rdfsClass);
        }
    }


    private static void AddRdfsClassHierarchy(Graph graph)
    {
        INode subClassOf = graph.CreateUriNode(
            new Uri(Namespaces.Rdfs + "subClassOf"));

        INode publication = graph.CreateUriNode(
            new Uri(RdfVocabulary.Publication));

        string[] subclasses =
        [
            RdfVocabulary.Book,
            RdfVocabulary.Article,
            RdfVocabulary.Thesis
        ];

        foreach (string subclassUri in subclasses)
        {
            INode subclass = graph.CreateUriNode(
                new Uri(subclassUri));

            graph.Assert(subclass, subClassOf, publication);
        }
    }


    private static void AddRdfsProperty(
        Graph graph,
        string propertyUri,
        string domainUri,
        string rangeUri)
    {
        INode property = graph.CreateUriNode(
            new Uri(propertyUri));

        INode rdfType = graph.CreateUriNode(
            new Uri(Namespaces.Rdf + "type"));

        INode rdfProperty = graph.CreateUriNode(
            new Uri(Namespaces.Rdf + "Property"));

        INode domain = graph.CreateUriNode(
            new Uri(Namespaces.Rdfs + "domain"));

        INode range = graph.CreateUriNode(
            new Uri(Namespaces.Rdfs + "range"));

        graph.Assert(property, rdfType, rdfProperty);

        graph.Assert(
            property,
            domain,
            graph.CreateUriNode(new Uri(domainUri)));

        graph.Assert(
            property,
            range,
            graph.CreateUriNode(new Uri(rangeUri)));
    }


    private static void AddRdfsProperties(Graph graph)
    {
        string publication = RdfVocabulary.Publication;
        string literal = Namespaces.Rdfs + "Literal";
        string integer = Namespaces.Xsd + "integer";

        AddRdfsProperty(graph, RdfVocabulary.Title, publication, literal);
        AddRdfsProperty(graph, RdfVocabulary.Creator, publication, literal);
        AddRdfsProperty(graph, RdfVocabulary.Year, publication, integer);
        AddRdfsProperty(graph, RdfVocabulary.Isbn, publication, literal);
        AddRdfsProperty(graph, RdfVocabulary.Journal, publication, literal);
        AddRdfsProperty(graph, RdfVocabulary.Doi, publication, literal);
        AddRdfsProperty(graph, RdfVocabulary.University, publication, literal);
        AddRdfsProperty(graph, RdfVocabulary.Degree, publication, literal);
        AddRdfsProperty(graph, RdfVocabulary.Cites, publication, publication);
    }

    public void SaveAsTurtle(Graph graph, string outputFilePath)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputFilePath);

        CompressingTurtleWriter writer = new();

        writer.Save(graph, outputFilePath);
    }

    public void SaveAsRdfXml(Graph graph, string outputFilePath)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputFilePath);

        RdfXmlWriter writer = new();

        writer.Save(graph, outputFilePath);
    }

}
