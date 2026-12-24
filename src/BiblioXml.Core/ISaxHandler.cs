namespace BiblioXml.Core;

public interface ISaxHandler
{
    void StartElement(
        string namespaceUri,
        string localName,
        IReadOnlyDictionary<string, string> attributes);

    void EndElement(string namespaceUri, string localName);

    void Characters(string text);
}