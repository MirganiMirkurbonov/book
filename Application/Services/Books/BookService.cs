using Application.Common;
using Application.DTOs.Books;
using Application.Interfaces.Books;
using Domain.Entities.Books;
using Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Application.Services.Books;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IBookPageRepository _bookPageRepository;
    private readonly IBookParserFactory _parserFactory;

    public BookService(
        IBookRepository bookRepository,
        IBookPageRepository bookPageRepository,
        IBookParserFactory parserFactory)
    {
        _bookRepository = bookRepository;
        _bookPageRepository = bookPageRepository;
        _parserFactory = parserFactory;
    }

    public async Task<Result<BookDto>> UploadBookAsync(Guid userId, IFormFile file, string title, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
        if (string.IsNullOrEmpty(extension))
        {
            return Result.Failure<BookDto>("Invalid file extension");
        }

        var format = _parserFactory.GetFormatFromExtension(extension);
        if (!format.HasValue)
        {
            return Result.Failure<BookDto>($"Unsupported file format: {extension}");
        }

        var parser = _parserFactory.GetParser(format.Value);

        ParsedBookResult parsedResult;
        await using (var stream = file.OpenReadStream())
        {
            parsedResult = await parser.ParseAsync(stream, cancellationToken);
        }

        if (parsedResult.Pages.Count == 0)
        {
            return Result.Failure<BookDto>("Could not extract any content from the file");
        }

        var book = new Book
        {
            UserId = userId,
            Title = title.Trim(),
            OriginalFileName = file.FileName,
            FileFormat = format.Value,
            FileSizeBytes = file.Length,
            TotalPages = parsedResult.Pages.Count,
            TotalWordCount = parsedResult.TotalWordCount
        };

        var createdBook = await _bookRepository.CreateAsync(book, cancellationToken);

        var bookPages = parsedResult.Pages.Select(p => new BookPage
        {
            BookId = createdBook.Id,
            PageNumber = p.PageNumber,
            Content = p.Content,
            WordCount = p.WordCount
        });

        await _bookPageRepository.CreateManyAsync(bookPages, cancellationToken);

        return MapToBookDto(createdBook);
    }

    public async Task<Result<PaginatedBooksDto>> GetUserBooksAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var (items, totalCount) = await _bookRepository.GetByUserIdAsync(userId, page, pageSize, cancellationToken);

        var bookItems = items.Select(MapToBookListItemDto).ToList();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PaginatedBooksDto(bookItems, totalCount, page, pageSize, totalPages);
    }

    public async Task<Result<BookDto>> GetBookByIdAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdForUserAsync(bookId, userId, cancellationToken);
        if (book == null)
        {
            return Result.Failure<BookDto>("Book not found");
        }

        return MapToBookDto(book);
    }

    public async Task<Result<BookPageDto>> GetPageAsync(Guid userId, Guid bookId, int pageNumber, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdForUserAsync(bookId, userId, cancellationToken);
        if (book == null)
        {
            return Result.Failure<BookPageDto>("Book not found");
        }

        if (pageNumber < 1 || pageNumber > book.TotalPages)
        {
            return Result.Failure<BookPageDto>($"Page number must be between 1 and {book.TotalPages}");
        }

        var page = await _bookPageRepository.GetByBookIdAndPageNumberAsync(bookId, pageNumber, cancellationToken);
        if (page == null)
        {
            return Result.Failure<BookPageDto>("Page not found");
        }

        return MapToBookPageDto(page);
    }

    public async Task<Result<IReadOnlyList<BookPageDto>>> GetPagesAsync(Guid userId, Guid bookId, int startPage, int endPage, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdForUserAsync(bookId, userId, cancellationToken);
        if (book == null)
        {
            return Result.Failure<IReadOnlyList<BookPageDto>>("Book not found");
        }

        if (startPage < 1) startPage = 1;
        if (endPage > book.TotalPages) endPage = book.TotalPages;
        if (startPage > endPage)
        {
            return Result.Failure<IReadOnlyList<BookPageDto>>("Start page cannot be greater than end page");
        }

        var pages = await _bookPageRepository.GetPageRangeAsync(bookId, startPage, endPage, cancellationToken);
        var pageDtos = pages.Select(MapToBookPageDto).ToList();

        return pageDtos;
    }

    public async Task<Result> DeleteBookAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdForUserAsync(bookId, userId, cancellationToken);
        if (book == null)
        {
            return Result.Failure("Book not found");
        }

        await _bookPageRepository.DeleteByBookIdAsync(bookId, cancellationToken);
        await _bookRepository.DeleteAsync(book, cancellationToken);

        return Result.Success();
    }

    private static BookDto MapToBookDto(Book book)
    {
        return new BookDto(
            book.Id,
            book.Title,
            book.OriginalFileName,
            book.FileFormat,
            book.FileSizeBytes,
            book.TotalPages,
            book.TotalWordCount,
            book.CreatedAt,
            book.UpdatedAt
        );
    }

    private static BookListItemDto MapToBookListItemDto(Book book)
    {
        return new BookListItemDto(
            book.Id,
            book.Title,
            book.FileFormat,
            book.TotalPages,
            book.TotalWordCount,
            book.CreatedAt
        );
    }

    private static BookPageDto MapToBookPageDto(BookPage page)
    {
        return new BookPageDto(
            page.Id,
            page.PageNumber,
            page.Content,
            page.WordCount
        );
    }
}
