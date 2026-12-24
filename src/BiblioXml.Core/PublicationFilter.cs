namespace BiblioXml.Core;

public record PublicationFilter(
    string? Type = null,
    string? Author = null,
    string? Title = null,
    int? YearFrom = null,
    int? YearTo = null,
    string? Cites = null);

public record PublicationSummary(
    string Id,
    string Type,
    string Title,
    int? Year);