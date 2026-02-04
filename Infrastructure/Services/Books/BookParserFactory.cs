using Application.Interfaces.Books;
using Domain.Enums;

namespace Infrastructure.Services.Books;

public class BookParserFactory : IBookParserFactory
{
    private readonly IEnumerable<IBookParser> _parsers;
    private readonly Dictionary<string, BookFormat> _extensionMap;

    public BookParserFactory(IEnumerable<IBookParser> parsers)
    {
        _parsers = parsers;
        _extensionMap = new Dictionary<string, BookFormat>(StringComparer.OrdinalIgnoreCase)
        {
            { ".pdf", BookFormat.Pdf },
            { ".epub", BookFormat.Epub },
            { ".txt", BookFormat.Txt },
            { ".fb2", BookFormat.Fb2 }
        };
    }

    public IBookParser GetParser(BookFormat format)
    {
        var parser = _parsers.FirstOrDefault(p => p.SupportedFormat == format);
        if (parser == null)
        {
            throw new NotSupportedException($"No parser available for format: {format}");
        }
        return parser;
    }

    public bool IsFormatSupported(string fileExtension)
    {
        return _extensionMap.ContainsKey(fileExtension);
    }

    public BookFormat? GetFormatFromExtension(string fileExtension)
    {
        return _extensionMap.TryGetValue(fileExtension, out var format) ? format : null;
    }
}
