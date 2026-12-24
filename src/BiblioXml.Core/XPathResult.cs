
namespace BiblioXml.Core;

public enum XPathResultKind
{
    NodeSet,
    Number,
    String,
    Boolean
}

public record XPathNodeSummary(
    string NodeType,
    string Name,
    string Value);

public record XPathResult(
    XPathResultKind Kind,
    IReadOnlyList<XPathNodeSummary> Nodes,
    string? Scalar);
