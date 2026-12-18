
using BiblioXml.Core;

if (args.Length == 0)
{
    Console.WriteLine("Usage: BiblioXml check <file-path>");
    return;
}

if (args.Length != 2 || args[0] != "check")
{
    Console.WriteLine("Usage: BiblioXml check <file-path>");
    return;
}

string path = args[1];

if (!File.Exists(path))
{
    Console.WriteLine($"ERROR: File not found: {path}");
    return;
}

string xml = File.ReadAllText(path);

var checker = new WellFormednessChecker();

var result = checker.Check(xml);

if (result.IsWellFormed)
{
    Console.WriteLine($"OK: {path} is well-formed");
}
else
{
    Console.WriteLine(
        $"ERROR line {result.LineNumber}, position {result.LinePosition}: {result.ErrorMessage}"
    );
}
