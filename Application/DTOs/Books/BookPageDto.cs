namespace Application.DTOs.Books;

public record BookPageDto(
    Guid Id,
    int PageNumber,
    string Content,
    int WordCount
);
