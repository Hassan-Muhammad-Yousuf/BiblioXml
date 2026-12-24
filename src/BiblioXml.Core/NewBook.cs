
namespace BiblioXml.Core;

public record NewBook(
    string Id,
    string Title,
    IReadOnlyList<string> Creators,
    int Year,
    string Isbn,
    string? Language = null);
