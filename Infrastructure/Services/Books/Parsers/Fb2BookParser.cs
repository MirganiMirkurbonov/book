using System.Text;
using Application.Interfaces.Books;
using Domain.Enums;
using Fb2.Document;
using Fb2.Document.Models;
using Fb2.Document.Models.Base;

namespace Infrastructure.Services.Books.Parsers;

public class Fb2BookParser : IBookParser
{
    public BookFormat SupportedFormat => BookFormat.Fb2;

    public async Task<ParsedBookResult> ParseAsync(Stream fileStream, CancellationToken cancellationToken = default)
    {
        var pages = new List<ParsedPage>();
        var totalWordCount = 0;

        var fb2Document = new Fb2Document();
        await fb2Document.LoadAsync(fileStream);

        if (fb2Document.Book == null)
        {
            return new ParsedBookResult(pages, totalWordCount);
        }

        var pageNumber = 1;

        foreach (var body in fb2Document.Bodies)
        {
            var sections = body.GetDescendants<BodySection>().ToList();

            if (sections.Count > 0)
            {
                foreach (var section in sections)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var text = ExtractTextFromContainer(section);
                    if (string.IsNullOrWhiteSpace(text))
                        continue;

                    var wordCount = CountWords(text);
                    totalWordCount += wordCount;

                    pages.Add(new ParsedPage(pageNumber++, text, wordCount));
                }
            }
            else
            {
                // No sections, extract from body directly
                var text = ExtractTextFromContainer(body);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    var wordCount = CountWords(text);
                    totalWordCount += wordCount;
                    pages.Add(new ParsedPage(pageNumber++, text, wordCount));
                }
            }
        }

        return new ParsedBookResult(pages, totalWordCount);
    }

    private static string ExtractTextFromContainer(Fb2Container container)
    {
        var sb = new StringBuilder();

        // Get all text elements from the container
        var textElements = container.GetDescendants<Fb2Element>().ToList();

        foreach (var element in textElements)
        {
            var content = element.Content;
            if (!string.IsNullOrWhiteSpace(content))
            {
                sb.AppendLine(content);
            }
        }

        return sb.ToString().Trim();
    }

    private static int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
