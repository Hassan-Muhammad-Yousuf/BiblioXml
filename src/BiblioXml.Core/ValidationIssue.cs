namespace BiblioXml.Core;

public record ValidationIssue
    (
        string Message, 
        int LineNumber, 
        int LinePosition
    );