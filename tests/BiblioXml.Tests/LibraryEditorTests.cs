
using BiblioXml.Core;

namespace BiblioXml.Tests;

public class LibraryEditorTests
{
    private static readonly string[] Schemas =
        TestFiles.LibrarySchemas();

    private static string OriginalXml =>
        TestFiles.Read("data/library.xml");

    private static string AddValidBook(string? language = null)
    {
        var book = new NewBook(
            Id: "b-new",
            Title: "Learning XML",
            Creators: new[] { "Alice Smith", "Bob Jones" },
            Year: 2024,
            Isbn: "9780679785897",
            Language: language);

        return new LibraryEditor().AddBook(OriginalXml, book);
    }

    private static ValidationReport Validate(string xml)
    {
        var validator = new XsdValidator();
        return validator.Validate(xml, Schemas);
    }

    [Fact]
    public void AddingValidBook_ProducesSchemaValidXml()
    {
        string updated = AddValidBook();

        ValidationReport report = Validate(updated);

        Assert.True(report.IsValid);
    }

    [Fact]
    public void AddingBook_PreservesExistingTitles()
    {
        string original = OriginalXml;
        string updated = AddValidBook();

        var reader = new DublinCoreReader();

        var originalTitles = reader.GetTitles(original);
        var updatedTitles = reader.GetTitles(updated);

        Assert.Equal(originalTitles.Count + 1, updatedTitles.Count);

        foreach (string title in originalTitles)
        {
            Assert.Contains(title, updatedTitles);
        }

        Assert.Contains("Learning XML", updatedTitles);
    }

    [Fact]
    public void Serialization_DoesNotDuplicateNamespaceDeclarations()
    {
        string updated = AddValidBook();

        Assert.Equal(
            1,
            CountOccurrences(updated, "xmlns:dc="));

        Assert.Equal(
            1,
            CountOccurrences(
                updated,
                "xmlns=\"urn:biblioxml:library:1.0\""));
    }

    [Fact]
    public void DuplicateId_ProducesSchemaInvalidXml()
    {
        var book = new NewBook(
            Id: "b1",
            Title: "Duplicate ID",
            Creators: new[] { "Alice Smith" },
            Year: 2024,
            Isbn: "9780679785897");

        string updated =
            new LibraryEditor().AddBook(OriginalXml, book);

        ValidationReport report = Validate(updated);

        Assert.False(report.IsValid);
    }

    [Fact]
    public void NoCreators_ProducesSchemaInvalidXml()
    {
        var book = new NewBook(
            Id: "b-empty",
            Title: "No Creator",
            Creators: Array.Empty<string>(),
            Year: 2024,
            Isbn: "9780679785897");

        string updated =
            new LibraryEditor().AddBook(OriginalXml, book);

        ValidationReport report = Validate(updated);

        Assert.False(report.IsValid);
    }

    [Fact]
    public void SpecialCharacters_AreEscapedAndPreserved()
    {
        const string title = "Research & Development <XML>";

        var book = new NewBook(
            Id: "b-special",
            Title: title,
            Creators: new[] { "Alice Smith" },
            Year: 2024,
            Isbn: "9780679785897");

        string updated =
            new LibraryEditor().AddBook(OriginalXml, book);

        Assert.Contains(
            "Research &amp; Development &lt;XML&gt;",
            updated);

        var reader = new DublinCoreReader();

        Assert.Contains(title, reader.GetTitles(updated));
    }

    [Fact]
    public void Serialization_DoesNotIncludeUtf8Bom()
    {
        string updated = AddValidBook();

        Assert.False(updated.StartsWith('\uFEFF'));
    }

    [Fact]
    public void LanguageAttribute_IsAddedWhenProvided()
    {
        string updated = AddValidBook(language: "en");

        Assert.Contains("language=\"en\"", updated);

        Assert.True(Validate(updated).IsValid);
    }

    private static int CountOccurrences(string text, string value)
    {
        return text.Split(value).Length - 1;
    }
}
