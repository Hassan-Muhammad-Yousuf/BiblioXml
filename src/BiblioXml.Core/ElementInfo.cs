namespace BiblioXml.Core;

public record ElementInfo
(
    string Prefix,
    string LocalName,
    string NamespaceUri,
    int Depth
);