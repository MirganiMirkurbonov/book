using Domain.Enums;

namespace Application.DTOs.Books;

public record BookDto(
    Guid Id,
    string Title,
    string OriginalFileName,
    BookFormat FileFormat,
    long FileSizeBytes,
    int TotalPages,
    int TotalWordCount,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
