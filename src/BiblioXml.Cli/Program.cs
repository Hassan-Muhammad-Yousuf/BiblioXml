using System.Xml;
using System.Xml.Schema;
using BiblioXml.Core;
using System.Xml.XPath;
using System.Text;
using System.Xml.Xsl;
using VDS.RDF;
using VDS.RDF.Query;

if (args.Length < 2)
{
    PrintUsage();
    return 1;
}

string command = args[0];

if (command is "generate" or "benchmark")
{
    return RunTool(args);
}

string path = args[1];

if (command == "validate-xsd" && args.Length < 3)
{
    PrintUsage();
    return 1;
}

if (command == "search" && args.Length < 3)
{
    PrintUsage();
    return 1;
}

if (command == "transform" && args.Length < 3)
{
    PrintUsage();
    return 1;
}

if (command == "sparql" && args.Length != 3)
{
    PrintUsage();
    return 1;
}

if (!File.Exists(path))
{
    Console.WriteLine($"File not found: {path}");
    return 1;
}

string xml = File.ReadAllText(path);

// Validate XML once before executing any command.
var checker = new WellFormednessChecker();
var result = checker.Check(xml);

if (!result.IsWellFormed)
{
    PrintXmlError(result);
    return 1;
}

if (command == "sparql")
{
    string queryPath = args[2];

    if (!File.Exists(queryPath))
    {
        Console.WriteLine($"Query file not found: {queryPath}");
        return 1;
    }

    RdfConverter converter = new();
    Graph graph = converter.Convert(path);

    string queryText = File.ReadAllText(queryPath);

    SparqlQueryService service = new();

    object queryResult = service.Execute(graph, queryText);

    if (queryResult is SparqlResultSet results &&
    results.ResultsType == SparqlResultsType.Boolean)
    {
        // ASK query
        Console.WriteLine(results.Result ? "true" : "false");
    }
    else if (queryResult is SparqlResultSet selectResults)
    {
        // SELECT query
        foreach (string variable in selectResults.Variables)
        {
            Console.Write($"{variable,-60} | ");
        }

    Console.WriteLine();

    foreach (var row in selectResults)
    {
        foreach (string variable in selectResults.Variables)
        {
            string value;

            if (row.HasValue(variable))
            {
                INode node = row[variable];

                value = node is ILiteralNode literal
                    ? literal.Value
                    : node.ToString();
            }
            else
            {
                value = "(unbound)";
            }

            Console.Write($"{value,-60} | ");
        }

        Console.WriteLine();
    }
}
    else if (queryResult is Graph resultGraph)
    {
        // CONSTRUCT and DESCRIBE queries
        Console.WriteLine($"Query returned {resultGraph.Triples.Count} triples.");
    }

    return 0;
}

switch (command)
{
    case "check":
        Console.WriteLine($"OK: {path} is well-formed");
        return 0;

    case "namespaces":
    {
        var inspector = new NamespaceInspector();
        var elements = inspector.ListElements(xml);

        foreach (var element in elements)
        {
            string indentation = new string(' ', element.Depth * 2);

            string prefix = string.IsNullOrEmpty(element.Prefix)
                ? "(none)"
                : element.Prefix;

            Console.WriteLine(
                $"{indentation}{element.LocalName} " +
                $"(prefix: {prefix}, namespace: {element.NamespaceUri})");
        }

        return 0;
    }

    case "titles":
    {
        var dublinCoreReader = new DublinCoreReader();
        var titles = dublinCoreReader.GetTitles(xml);

        foreach (var title in titles)
        {
            Console.WriteLine(title);
        }

        return 0;
    }


    case "search":
    {
        Dictionary<string, List<string>> options;

        try
        {
            options = ParseOptions(args, 3);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return 1;
        }

        var extraNamespaces = new Dictionary<string, string>();

        if (options.TryGetValue("ns", out var namespaceValues))
        {
            foreach (string value in namespaceValues)
            {
                string[] parts = value.Split('=', 2);

                if (parts.Length != 2
                    || string.IsNullOrWhiteSpace(parts[0])
                    || string.IsNullOrWhiteSpace(parts[1]))
                {
                    Console.WriteLine(
                        $"Invalid namespace option: {value}. Expected prefix=uri.");
                    return 1;
                }

                extraNamespaces[parts[0]] = parts[1];
            }
        }

        try
        {
            var evaluator = new XPathEvaluator();

            XPathResult xpathResult = evaluator.Evaluate(
                xml,
                args[2],
                extraNamespaces);

            if (xpathResult.Kind == XPathResultKind.NodeSet)
            {
                Console.WriteLine(
                    xpathResult.Nodes.Count == 0
                        ? "0 node(s)."
                        : $"{xpathResult.Nodes.Count} node(s):");

                foreach (XPathNodeSummary node in xpathResult.Nodes)
                {
                    string value = node.Value;

                    if (value.Length > 80)
                    {
                        value = value[..79] + "…";
                    }

                    Console.WriteLine(
                        $"[{node.NodeType}] {node.Name}: {value}");
                }

                if (xpathResult.Nodes.Count == 0
                    && !args[2].Contains("lib:")
                    && !args[2].Contains("dc:"))
                {
                    Console.WriteLine(
                        "In XPath 1.0 unprefixed names never match the default namespace. Try `lib:`.");
                }
            }
            else
            {
                Console.WriteLine(
                    $"{xpathResult.Kind}: {xpathResult.Scalar}");
            }

            return 0;
        }
        catch (XPathException ex)
        {
            Console.WriteLine($"Invalid XPath: {ex.Message}");
            return 2;
        }
    }

    case "find":
    {
        Dictionary<string, List<string>> options;

        try
        {
            options = ParseOptions(args, 2);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return 1;
        }

        string[] allowedOptions =
        {
            "type", "author", "title",
            "year-from", "year-to", "cites"
        };

        if (options.Keys.Any(key => !allowedOptions.Contains(key))
            || options.Values.Any(values => values.Count != 1))
        {
            PrintUsage();
            return 1;
        }

        string? yearFromText = GetSingle(options, "year-from");
        string? yearToText = GetSingle(options, "year-to");

        int? yearFrom = null;
        int? yearTo = null;

        if (yearFromText is not null)
        {
            if (!int.TryParse(yearFromText, out int parsedYearFrom))
            {
                Console.WriteLine("Invalid year. Expected an integer.");
                return 1;
            }

            yearFrom = parsedYearFrom;
        }

        if (yearToText is not null)
        {
            if (!int.TryParse(yearToText, out int parsedYearTo))
            {
                Console.WriteLine("Invalid year. Expected an integer.");
                return 1;
            }

            yearTo = parsedYearTo;
        }
        var filter = new PublicationFilter(
            Type: GetSingle(options, "type"),
            Author: GetSingle(options, "author"),
            Title: GetSingle(options, "title"),
            YearFrom: yearFrom,
            YearTo: yearTo,
            Cites: GetSingle(options, "cites"));

        try
        {
            string expression =
                PublicationFinder.BuildExpression(filter);

            Console.WriteLine($"XPath: {expression}");

            var publications =
                new PublicationFinder().Find(xml, filter);

            if (publications.Count == 0)
            {
                Console.WriteLine("No publications found.");
                return 0;
            }

            foreach (PublicationSummary publication in publications)
            {
                string year = publication.Year?.ToString() ?? "N/A";

                Console.WriteLine(
                    $"{publication.Id}  {publication.Type}  " +
                    $"{year}  {publication.Title}");
            }

            return 0;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Invalid filter: {ex.Message}");
            return 1;
        }
    }

    case "transform":
    {
        Dictionary<string, List<string>> options;

        try
        {
            options = ParseOptions(args, 3);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return 1;
        }

        string[] allowedOptions = { "param", "out" };

        if (options.Keys.Any(key => !allowedOptions.Contains(key))
            || (options.TryGetValue("out", out var outputValues)
                && outputValues.Count != 1))
        {
            PrintUsage();
            return 1;
        }

        string stylesheetPath = args[2];

        if (!File.Exists(stylesheetPath))
        {
            Console.WriteLine($"Stylesheet not found: {stylesheetPath}");
            return 1;
        }

        var parameters = new Dictionary<string, string>();

        if (options.TryGetValue("param", out var parameterValues))
        {
            foreach (string value in parameterValues)
            {
                string[] parts = value.Split('=', 2);

                if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]))
                {
                    Console.WriteLine(
                        $"Invalid parameter: {value}. Expected name=value.");
                    return 1;
                }

                parameters[parts[0]] = parts[1];
            }
        }

        try
        {
            string stylesheet = File.ReadAllText(stylesheetPath);

            string transformed = new XsltTransformer().Transform(
                xml,
                stylesheet,
                parameters);

            if (options.TryGetValue("out", out outputValues))
            {
                File.WriteAllText(
                    outputValues[0],
                    transformed,
                    new UTF8Encoding(false));

                Console.WriteLine($"Wrote {outputValues[0]}.");
            }
            else
            {
                Console.WriteLine(transformed);
            }

            return 0;
        }
        catch (XsltException ex)
        {
            Console.WriteLine($"XSLT problem: {ex.Message}");
            return 2;
        }
    }

    case "stats":
    {
        var handler = new StatisticsHandler();
        var parser = new SaxStyleParser();

        parser.Parse(xml, handler);

        var stats = handler.Result;

        Console.WriteLine($"Publications: {stats.Publications}");
        Console.WriteLine($"  Books: {stats.Books}");
        Console.WriteLine($"  Articles: {stats.Articles}");
        Console.WriteLine($"  Theses: {stats.Theses}");
        Console.WriteLine($"Citations: {stats.Citations}");
        Console.WriteLine($"Distinct creators: {stats.DistinctCreators}");

        string earliest = stats.EarliestYear?.ToString() ?? "N/A";
        string latest = stats.LatestYear?.ToString() ?? "N/A";

        Console.WriteLine($"Earliest year: {earliest}");
        Console.WriteLine($"Latest year: {latest}");

        return 0;
    }
    
    case "validate-dtd":
    {
        var dtdValidator = new DtdValidator();

        var report = dtdValidator.Validate(
            xml,
            Path.GetFullPath(path));

        return PrintReport(path, "DTD", report);
    }

    case "validate-xsd":
    {
        var schemaTexts = new List<string>();

        foreach (string schemaPath in args[2..])
        {
            if (!File.Exists(schemaPath))
            {
                Console.WriteLine($"Schema file not found: {schemaPath}");
                return 1;
            }

            schemaTexts.Add(File.ReadAllText(schemaPath));
        }

        try
        {
            var xsdValidator = new XsdValidator();
            var report = xsdValidator.Validate(xml, schemaTexts);

            return PrintReport(path, "XSD", report);
        }
        catch (XmlSchemaException ex)
        {
            Console.WriteLine($"Schema problem: {ex.Message}");
            return 2;
        }
        catch (XmlException ex)
        {
            Console.WriteLine($"Schema problem: {ex.Message}");
            return 2;
        }
    }


    case "rdf":
    {
        if (args.Length != 6
            || args[2] != "--format"
            || args[4] != "--out")
        {
            PrintUsage();
            return 1;
        }

        string format = args[3];
        string outputPath = args[5];

        try
        {
            var converter = new RdfConverter();
            Graph graph = converter.Convert(path);

            switch (format.ToLowerInvariant())
            {
                case "turtle":
                    converter.SaveAsTurtle(graph, outputPath);
                    break;

                case "rdfxml":
                    converter.SaveAsRdfXml(graph, outputPath);
                    break;

                default:
                    Console.WriteLine(
                        "Unsupported RDF format. Use turtle or rdfxml.");
                    return 1;
            }

            Console.WriteLine(
                $"RDF graph written to {outputPath} ({format}).");

            return 0;
        }
        catch (Exception ex) when (
            ex is InvalidOperationException
            || ex is IOException
            || ex is ArgumentException)
        {
            Console.WriteLine($"RDF conversion failed: {ex.Message}");
            return 2;
        }
    }


    case "add-book":
    {
        Dictionary<string, List<string>> options;

        try
        {
            options = ParseOptions(args, 2);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return 1;
        }

        string? id = GetSingle(options, "id");
        string? title = GetSingle(options, "title");
        string? isbn = GetSingle(options, "isbn");
        string? yearText = GetSingle(options, "year");
        string? language = GetSingle(options, "language");

        List<string>? authors = options.GetValueOrDefault("author");

        if (string.IsNullOrWhiteSpace(id)
            || string.IsNullOrWhiteSpace(title)
            || string.IsNullOrWhiteSpace(isbn)
            || authors is null
            || authors.Count == 0
            || authors.Any(string.IsNullOrWhiteSpace)
            || !int.TryParse(yearText, out int year))
        {
            PrintUsage();
            return 1;
        }

        var book = new NewBook(
            id,
            title,
            authors,
            year,
            isbn,
            language);

        string updated =
            new LibraryEditor().AddBook(xml, book);

        string schemaDirectory =
            GetSingle(options, "schemas") ?? "schemas";

        string librarySchemaPath =
            Path.Combine(schemaDirectory, "library.xsd");

        string dcSchemaPath =
            Path.Combine(schemaDirectory, "dc.xsd");

        if (!File.Exists(librarySchemaPath))
        {
            Console.WriteLine(
                $"Schema file not found: {librarySchemaPath}");
            return 1;
        }

        if (!File.Exists(dcSchemaPath))
        {
            Console.WriteLine(
                $"Schema file not found: {dcSchemaPath}");
            return 1;
        }

        var schemaTexts = new[]
        {
            File.ReadAllText(librarySchemaPath),
            File.ReadAllText(dcSchemaPath)
        };

        try
        {
            var validator = new XsdValidator();
            var report = validator.Validate(updated, schemaTexts);

            if (!report.IsValid)
            {
                PrintReport(path, "XSD", report);
                Console.WriteLine("Nothing was written.");
                return 1;
            }
        }
        catch (XmlSchemaException ex)
        {
            Console.WriteLine($"Schema problem: {ex.Message}");
            Console.WriteLine("Nothing was written.");
            return 2;
        }
        catch (XmlException ex)
        {
            Console.WriteLine($"Schema problem: {ex.Message}");
            Console.WriteLine("Nothing was written.");
            return 2;
        }

        var ruleChecker = new BusinessRuleChecker();
        IReadOnlyList<RuleViolation> violations =
            ruleChecker.Check(updated);

        if (violations.Count > 0)
        {
            foreach (RuleViolation violation in violations)
            {
                Console.WriteLine(
                    $"RULE {violation.Rule} [{violation.PublicationId}]: " +
                    violation.Message);
            }

            Console.WriteLine($"{violations.Count} business rule violation(s) found.");
            Console.WriteLine("Nothing was written.");

            return 1;
        }


        File.WriteAllText(path, updated);

        Console.WriteLine($"Added book {id} to {path}.");
        return 0;
    }

    case "check-rules":
    {
        var businessRuleChecker = new BusinessRuleChecker();

        IReadOnlyList<RuleViolation> violations =
            businessRuleChecker.Check(xml);

        if (violations.Count == 0)
        {
            var statisticsHandler = new StatisticsHandler();
            var parser = new SaxStyleParser();

            parser.Parse(xml, statisticsHandler);

            Console.WriteLine(
                $"OK: all {statisticsHandler.Result.Publications} " +
                "publications satisfy the business rules.");

            return 0;
        }

        foreach (RuleViolation violation in violations)
        {
            Console.WriteLine(
                $"RULE {violation.Rule} [{violation.PublicationId}]: " +
                violation.Message);
        }

        Console.WriteLine(
            $"{violations.Count} business rule violation(s) found.");

        return 1;
    }

    default:
        PrintUsage();
        return 1;
}

static void PrintXmlError(WellFormednessResult result)
{
    Console.WriteLine(
        $"ERROR line {result.LineNumber}, " +
        $"position {result.LinePosition}: {result.ErrorMessage}");
}
static int PrintReport(
    string path,
    string grammar,
    ValidationReport report)
{
    if (report.IsValid)
    {
        Console.WriteLine($"OK: {path} is valid against its {grammar}");
        return 0;
    }

    foreach (var issue in report.Issues)
    {
        Console.WriteLine(
            $"ERROR line {issue.LineNumber}, position {issue.LinePosition}: {issue.Message}");
    }

    Console.WriteLine($"{report.Issues.Count} problem(s) found.");
    return 1;
}


static void PrintUsage()
{
    Console.WriteLine("Usage:");
    Console.WriteLine(
        "  BiblioXml <check|namespaces|titles|stats|check-rules|validate-dtd> <file-path>");
    Console.WriteLine(
        "  BiblioXml validate-xsd <document> <schema> [<schema> ...]");
    Console.WriteLine(
        "  BiblioXml add-book <file> --id <id> --title <title> " +
        "--author <name> [--author <name> ...] --year <year> " +
        "--isbn <isbn> [--language <language>] [--schemas <directory>]");
    Console.WriteLine("  BiblioXml generate <book-count> <output-file>");
    Console.WriteLine("  BiblioXml benchmark <file-path>");
    Console.WriteLine(
        "  BiblioXml search <file> <xpath-expression> [--ns <prefix=uri> ...]");
    Console.WriteLine(
        "  BiblioXml find <file> [--type <type>] [--author <name>] " +
        "[--title <title>] [--year-from <year>] [--year-to <year>] " +
        "[--cites <id>]");
    Console.WriteLine(
        "  BiblioXml transform <xml-file> <stylesheet-file> " +
        "[--param name=value ...] [--out <file>]");
    Console.WriteLine(
        "  BiblioXml rdf <xml-file> --format <turtle|rdfxml> --out <output-file>");
    Console.WriteLine(
        "  BiblioXml sparql <xml-file> <query-file>");
}



static int RunTool(string[] args)
{
    if (args[0] == "generate")
    {
        if (args.Length != 3 ||
            !int.TryParse(args[1], out int count) ||
            count < 1)
        {
            Console.WriteLine(
                "Usage: BiblioXml generate <book-count> <output-file>");
            return 1;
        }

        using var output = File.Create(args[2]);

        new LibraryGenerator().Write(output, count);

        Console.WriteLine($"Wrote {count} books to {args[2]}.");
        return 0;
    }

    if (args.Length != 2)
    {
        Console.WriteLine("Usage: BiblioXml benchmark <file-path>");
        return 1;
    }

    return RunBenchmark(args[1]);
}

static int RunBenchmark(string path)
{
    if (!File.Exists(path))
    {
        Console.WriteLine($"File not found: {path}");
        return 1;
    }

    double fileMb =
        new FileInfo(path).Length / 1024.0 / 1024.0;

    Console.WriteLine($"File size: {fileMb:F1} MB");

    long saxBytes = MeasureRetainedBytes(() =>
    {
        var handler = new StatisticsHandler();

        using var reader = File.OpenText(path);

        new SaxStyleParser().Parse(reader, handler);

        return handler.Result;
    }, out long saxMs);

    long domBytes = MeasureRetainedBytes(() =>
    {
        var document = new System.Xml.XmlDocument();
        document.Load(path);
        return document;
    }, out long domMs);

    Console.WriteLine(
        $"SAX-style: {saxMs} ms, memory kept afterwards " +
        $"{saxBytes / 1024.0 / 1024.0:F2} MB");

    Console.WriteLine(
        $"DOM      : {domMs} ms, memory kept afterwards " +
        $"{domBytes / 1024.0 / 1024.0:F2} MB");

    return 0;
}

static long MeasureRetainedBytes(
    Func<object> work,
    out long elapsedMs)
{
    GC.Collect();

    long before = GC.GetTotalMemory(forceFullCollection: true);

    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    object result = work();

    stopwatch.Stop();

    elapsedMs = stopwatch.ElapsedMilliseconds;

    long after = GC.GetTotalMemory(forceFullCollection: true);

    GC.KeepAlive(result);

    return after - before;
}


static Dictionary<string, List<string>> ParseOptions(
    string[] args,
    int startIndex)
{
    var options = new Dictionary<string, List<string>>();

    for (int i = startIndex; i < args.Length; i += 2)
    {
        string key = args[i];

        if (!key.StartsWith("--") || i + 1 >= args.Length)
        {
            throw new ArgumentException(
                $"Unexpected or incomplete option: {key}");
        }

        key = key[2..];

        if (!options.TryGetValue(key, out var values))
        {
            values = new List<string>();
            options[key] = values;
        }

        values.Add(args[i + 1]);
    }

    return options;
}

static string? GetSingle(
    Dictionary<string, List<string>> options,
    string key) =>
    options.TryGetValue(key, out var values)
        ? values[0]
        : null;
