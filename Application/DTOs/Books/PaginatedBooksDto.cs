namespace Application.DTOs.Books;

public record PaginatedBooksDto(
    IReadOnlyList<BookListItemDto> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
