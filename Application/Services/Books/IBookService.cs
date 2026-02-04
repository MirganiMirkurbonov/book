using Application.Common;
using Application.DTOs.Books;
using Microsoft.AspNetCore.Http;

namespace Application.Services.Books;

public interface IBookService
{
    Task<Result<BookDto>> UploadBookAsync(Guid userId, IFormFile file, string title, CancellationToken cancellationToken = default);
    Task<Result<PaginatedBooksDto>> GetUserBooksAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<BookDto>> GetBookByIdAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default);
    Task<Result<BookPageDto>> GetPageAsync(Guid userId, Guid bookId, int pageNumber, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<BookPageDto>>> GetPagesAsync(Guid userId, Guid bookId, int startPage, int endPage, CancellationToken cancellationToken = default);
    Task<Result> DeleteBookAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default);
}
