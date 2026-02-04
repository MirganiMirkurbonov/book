using Domain.Enums;

namespace Application.Interfaces.Books;

public interface IBookParserFactory
{
    IBookParser GetParser(BookFormat format);
    bool IsFormatSupported(string fileExtension);
    BookFormat? GetFormatFromExtension(string fileExtension);
}
