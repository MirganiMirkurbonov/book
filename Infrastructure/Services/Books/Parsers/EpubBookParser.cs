using System.Text.RegularExpressions;
using Application.Interfaces.Books;
using Domain.Enums;
using VersOne.Epub;

namespace Infrastructure.Services.Books.Parsers;

public partial class EpubBookParser : IBookParser
{
    public BookFormat SupportedFormat => BookFormat.Epub;

    public async Task<ParsedBookResult> ParseAsync(Stream fileStream, CancellationToken cancellationToken = default)
    {
        var pages = new List<ParsedPage>();
        var totalWordCount = 0;

        using var memoryStream = new MemoryStream();
        await fileStream.CopyToAsync(memoryStream, cancellationToken);
        memoryStream.Position = 0;

        var book = await EpubReader.ReadBookAsync(memoryStream);

        var pageNumber = 1;
        foreach (var textContent in book.ReadingOrder)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var text = StripHtml(textContent.Content);
            if (string.IsNullOrWhiteSpace(text))
                continue;

            var wordCount = CountWords(text);
            totalWordCount += wordCount;

            pages.Add(new ParsedPage(pageNumber++, text, wordCount));
        }

        return new ParsedBookResult(pages, totalWordCount);
    }

    private static string StripHtml(string html)
    {
        if (string.IsNullOrEmpty(html))
            return string.Empty;

        // Remove script and style elements
        var noScripts = ScriptStyleRegex().Replace(html, string.Empty);

        // Replace common block elements with newlines
        var withBreaks = BlockElementRegex().Replace(noScripts, "\n");

        // Remove all remaining HTML tags
        var noTags = HtmlTagRegex().Replace(withBreaks, string.Empty);

        // Decode HTML entities
        var decoded = System.Net.WebUtility.HtmlDecode(noTags);

        // Normalize whitespace
        var normalized = WhitespaceRegex().Replace(decoded, " ");

        // Normalize multiple newlines
        var cleanedNewlines = MultipleNewlinesRegex().Replace(normalized, "\n\n");

        return cleanedNewlines.Trim();
    }

    private static int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    [GeneratedRegex(@"<(script|style)[^>]*>.*?</\1>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex ScriptStyleRegex();

    [GeneratedRegex(@"</(p|div|br|h[1-6]|li|tr)>", RegexOptions.IgnoreCase)]
    private static partial Regex BlockElementRegex();

    [GeneratedRegex(@"<[^>]+>")]
    private static partial Regex HtmlTagRegex();

    [GeneratedRegex(@"[ \t]+")]
    private static partial Regex WhitespaceRegex();

    [GeneratedRegex(@"\n{3,}")]
    private static partial Regex MultipleNewlinesRegex();
}
