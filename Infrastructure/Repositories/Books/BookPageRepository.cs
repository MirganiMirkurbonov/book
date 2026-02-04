using Application.Interfaces.Books;
using Domain.Entities.Books;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Books;

public class BookPageRepository : IBookPageRepository
{
    private readonly ApplicationDbContext _context;

    public BookPageRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BookPage?> GetByBookIdAndPageNumberAsync(Guid bookId, int pageNumber, CancellationToken cancellationToken = default)
    {
        return await _context.BookPages
            .FirstOrDefaultAsync(p => p.BookId == bookId && p.PageNumber == pageNumber, cancellationToken);
    }

    public async Task<IReadOnlyList<BookPage>> GetPageRangeAsync(Guid bookId, int startPage, int endPage, CancellationToken cancellationToken = default)
    {
        return await _context.BookPages
            .Where(p => p.BookId == bookId && p.PageNumber >= startPage && p.PageNumber <= endPage)
            .OrderBy(p => p.PageNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task CreateManyAsync(IEnumerable<BookPage> pages, CancellationToken cancellationToken = default)
    {
        var pageList = pages.ToList();
        foreach (var page in pageList)
        {
            page.Id = Guid.NewGuid();
        }

        _context.BookPages.AddRange(pageList);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        var pages = await _context.BookPages
            .Where(p => p.BookId == bookId)
            .ToListAsync(cancellationToken);

        _context.BookPages.RemoveRange(pages);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
