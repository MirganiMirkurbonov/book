using Application.Interfaces.Books;
using Domain.Enums;

namespace Infrastructure.Services.Books.Parsers;

public class TxtBookParser : IBookParser
{
    private const int CharsPerPage = 3000;

    public BookFormat SupportedFormat => BookFormat.Txt;

    public async Task<ParsedBookResult> ParseAsync(Stream fileStream, CancellationToken cancellationToken = default)
    {
        var pages = new List<ParsedPage>();
        var totalWordCount = 0;

        using var reader = new StreamReader(fileStream);
        var content = await reader.ReadToEndAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(content))
        {
            return new ParsedBookResult(pages, 0);
        }

        var pageNumber = 1;
        var currentIndex = 0;

        while (currentIndex < content.Length)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var endIndex = Math.Min(currentIndex + CharsPerPage, content.Length);

            // Try to find a good break point (end of paragraph or sentence)
            if (endIndex < content.Length)
            {
                var breakIndex = FindBreakPoint(content, currentIndex, endIndex);
                if (breakIndex > currentIndex)
                {
                    endIndex = breakIndex;
                }
            }

            var pageContent = content.Substring(currentIndex, endIndex - currentIndex).Trim();

            if (!string.IsNullOrWhiteSpace(pageContent))
            {
                var wordCount = CountWords(pageContent);
                totalWordCount += wordCount;
                pages.Add(new ParsedPage(pageNumber++, pageContent, wordCount));
            }

            currentIndex = endIndex;

            // Skip leading whitespace for the next page
            while (currentIndex < content.Length && char.IsWhiteSpace(content[currentIndex]))
            {
                currentIndex++;
            }
        }

        return new ParsedBookResult(pages, totalWordCount);
    }

    private static int FindBreakPoint(string content, int startIndex, int endIndex)
    {
        // Look for paragraph break first
        var paragraphBreak = content.LastIndexOf("\n\n", endIndex, endIndex - startIndex, StringComparison.Ordinal);
        if (paragraphBreak > startIndex)
        {
            return paragraphBreak + 2;
        }

        // Look for single newline
        var lineBreak = content.LastIndexOf('\n', endIndex - 1, endIndex - startIndex);
        if (lineBreak > startIndex)
        {
            return lineBreak + 1;
        }

        // Look for sentence end
        for (var i = endIndex - 1; i > startIndex; i--)
        {
            if (content[i] == '.' || content[i] == '!' || content[i] == '?')
            {
                if (i + 1 < content.Length && char.IsWhiteSpace(content[i + 1]))
                {
                    return i + 1;
                }
            }
        }

        // Look for space
        var spaceIndex = content.LastIndexOf(' ', endIndex - 1, endIndex - startIndex);
        if (spaceIndex > startIndex)
        {
            return spaceIndex + 1;
        }

        return endIndex;
    }

    private static int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
