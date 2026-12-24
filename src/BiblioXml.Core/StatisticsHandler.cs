using System.Text;

namespace BiblioXml.Core;

public class StatisticsHandler : ISaxHandler
{
    private int _books;
    private int _articles;
    private int _theses;
    private int _citations;

    private readonly HashSet<string> _creators = new();

    private int? _earliestYear;
    private int? _latestYear;

    private readonly StringBuilder _text = new();
    private string? _collecting;

    public LibraryStatistics Result =>
        new(
            _books,
            _articles,
            _theses,
            _citations,
            _creators.Count,
            _earliestYear,
            _latestYear);

    public void StartElement(
        string namespaceUri,
        string localName,
        IReadOnlyDictionary<string, string> attributes)
        {
            if (namespaceUri == Namespaces.Library)
            {
                switch (localName)
                {
                    case "book":
                        _books++;
                        break;

                    case "article":
                        _articles++;
                        break;

                    case "thesis":
                        _theses++;
                        break;

                    case "cites":
                        _citations++;
                        break;

                    case "year":
                        _collecting = "year";
                        _text.Clear();
                        break;
                }
            }
            else if (namespaceUri == Namespaces.DublinCore
                    && localName == "creator")
            {
                _collecting = "creator";
                _text.Clear();
            }
    }

    public void Characters(string text)
    {
        if (_collecting is not null)
        {
            _text.Append(text);
        }
    }

    public void EndElement(string namespaceUri, string localName)
    {
        if (namespaceUri == Namespaces.Library
            && _collecting == "year"
            && localName == "year")
        {
            if (int.TryParse(_text.ToString().Trim(), out int year))
            {
                _earliestYear = _earliestYear.HasValue
                    ? Math.Min(_earliestYear.Value, year)
                    : year;

                _latestYear = _latestYear.HasValue
                    ? Math.Max(_latestYear.Value, year)
                    : year;
            }

            _collecting = null;
        }
        else if (namespaceUri == Namespaces.DublinCore
                && _collecting == "creator"
                && localName == "creator")
        {
            string creator = _text.ToString().Trim();

            if (!string.IsNullOrEmpty(creator))
            {
                _creators.Add(creator);
            }

            _collecting = null;
        }
    }
}