
using System.Xml;

namespace BiblioXml.Core;

internal static class XPathNamespaces
{
    public static XmlNamespaceManager CreateManager(
        XmlNameTable nameTable,
        IReadOnlyDictionary<string, string>? extra)
    {
        var manager = new XmlNamespaceManager(nameTable);

        manager.AddNamespace("lib", Namespaces.Library);
        manager.AddNamespace("dc", Namespaces.DublinCore);

        if (extra is not null)
        {
            foreach (var (prefix, uri) in extra)
            {
                manager.AddNamespace(prefix, uri);
            }
        }

        return manager;
    }
}
