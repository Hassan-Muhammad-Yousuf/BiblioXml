
namespace BiblioXml.Core;

public enum XPathResultKind
{
    NodeSet,
    Number,
    String,
    Boolean
}

public record XPathItem(
    string NodeType,
    string Name,
    string Value);

public record XPathResult(
    XPathResultKind Kind,
    IReadOnlyList<XPathItem> Nodes,
    string? Scalar);
