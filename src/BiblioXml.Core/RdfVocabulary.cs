namespace BiblioXml.Core;

public static class RdfVocabulary
{
    // Classes
    public const string Publication = Namespaces.Bibliography + "Publication";
    public const string Book = Namespaces.Bibliography + "Book";
    public const string Article = Namespaces.Bibliography + "Article";
    public const string Thesis = Namespaces.Bibliography + "Thesis";

    // Properties
    public const string Title = Namespaces.Bibliography + "title";
    public const string Creator = Namespaces.Bibliography + "creator";
    public const string Year = Namespaces.Bibliography + "year";
    public const string Isbn = Namespaces.Bibliography + "isbn";
    public const string Journal = Namespaces.Bibliography + "journal";
    public const string Doi = Namespaces.Bibliography + "doi";
    public const string University = Namespaces.Bibliography + "university";
    public const string Degree = Namespaces.Bibliography + "degree";
    public const string Cites = Namespaces.Bibliography + "cites";
}