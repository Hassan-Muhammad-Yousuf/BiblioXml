
using BiblioXml.Core;

if (args.Length != 2)
{
    PrintUsage();
    return 1;
}

string command = args[0];
string path = args[1];

if (!File.Exists(path))
{
    Console.WriteLine($"File not found: {path}");
    return 1;
}

string xml = File.ReadAllText(path);

switch (command)
{
    case "check":
    {
        var checker = new WellFormednessChecker();
        var result = checker.Check(xml);

        if (result.IsWellFormed)
        {
            Console.WriteLine($"OK: {path} is well-formed");
            return 0;
        }

        PrintXmlError(result);
        return 1;
    }

    case "namespaces":
    {
        var checker = new WellFormednessChecker();
        var result = checker.Check(xml);

        if (!result.IsWellFormed)
        {
            PrintXmlError(result);
            return 1;
        }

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
        var checker = new WellFormednessChecker();
        var result = checker.Check(xml);

        if (!result.IsWellFormed)
        {
            PrintXmlError(result);
            return 1;
        }

        var reader = new DublinCoreReader();
        var titles = reader.GetTitles(xml);

        foreach (var title in titles)
        {
            Console.WriteLine(title);
        }

        return 0;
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

static void PrintUsage()
{
    Console.WriteLine(
        "Usage: BiblioXml <check|namespaces|titles> <file-path>");
}
