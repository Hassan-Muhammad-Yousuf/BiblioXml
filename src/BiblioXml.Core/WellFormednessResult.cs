namespace BiblioXml.Core;

public record WellFormednessResult(
    bool IsWellFormed,
    string? ErrorMessage,
    int LineNumber,
    int LinePosition
);