namespace BiblioXml.Core;

public record RuleViolation(
    string Rule,
    string PublicationId,
    string Message);