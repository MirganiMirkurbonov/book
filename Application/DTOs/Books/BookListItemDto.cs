using Domain.Enums;

namespace Application.DTOs.Books;

public record BookListItemDto(
    Guid Id,
    string Title,
    BookFormat FileFormat,
    int TotalPages,
    int TotalWordCount,
    DateTime CreatedAt
);
