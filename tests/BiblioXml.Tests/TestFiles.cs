
namespace BiblioXml.Tests;

internal static class TestFiles
{
    public static string FullPath(string relativePath) =>
        Path.Combine(AppContext.BaseDirectory, relativePath);

    public static string Read(string relativePath) =>
        File.ReadAllText(FullPath(relativePath));

    public static string[] LibrarySchemas() =>
        new[] { Read("schemas/library.xsd"), Read("schemas/dc.xsd") };

    public static IEnumerable<string> RelativePathsIn(string folder, string pattern = "*.xml")
    {
        string[] fullPaths = Directory.GetFiles(FullPath(folder), pattern);

        return fullPaths
            .Select(fullPath => Path.GetRelativePath(AppContext.BaseDirectory, fullPath))
            .OrderBy(relativePath => relativePath);
    }
}
