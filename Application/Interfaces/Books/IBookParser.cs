using Domain.Enums;

namespace Application.Interfaces.Books;

public interface IBookParser
{
    BookFormat SupportedFormat { get; }
    Task<ParsedBookResult> ParseAsync(Stream fileStream, CancellationToken cancellationToken = default);
}

public record ParsedBookResult(
    IReadOnlyList<ParsedPage> Pages,
    int TotalWordCount,
    IReadOnlyList<ParsedImage> Images);

public record ParsedPage(int PageNumber, string Content, int WordCount);

public record ParsedImage(
    int? PageNumber,
    byte[] Data,
    string FileName,
    string ContentType,
    int? Width,
    int? Height,
    int OrderIndex);
