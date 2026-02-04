using Application.Interfaces.Books;
using Domain.Enums;
using UglyToad.PdfPig;

namespace Infrastructure.Services.Books.Parsers;

public class PdfBookParser : IBookParser
{
    public BookFormat SupportedFormat => BookFormat.Pdf;

    public Task<ParsedBookResult> ParseAsync(Stream fileStream, CancellationToken cancellationToken = default)
    {
        var pages = new List<ParsedPage>();
        var totalWordCount = 0;

        using var document = PdfDocument.Open(fileStream);

        foreach (var page in document.GetPages())
        {
            cancellationToken.ThrowIfCancellationRequested();

            var text = page.Text ?? string.Empty;
            var wordCount = CountWords(text);
            totalWordCount += wordCount;

            pages.Add(new ParsedPage(page.Number, text, wordCount));
        }

        return Task.FromResult(new ParsedBookResult(pages, totalWordCount));
    }

    private static int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
