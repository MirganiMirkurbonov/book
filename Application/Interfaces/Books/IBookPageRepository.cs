using Domain.Entities.Books;

namespace Application.Interfaces.Books;

public interface IBookPageRepository
{
    Task<BookPage?> GetByBookIdAndPageNumberAsync(Guid bookId, int pageNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookPage>> GetPageRangeAsync(Guid bookId, int startPage, int endPage, CancellationToken cancellationToken = default);
    Task CreateManyAsync(IEnumerable<BookPage> pages, CancellationToken cancellationToken = default);
    Task DeleteByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default);
}
