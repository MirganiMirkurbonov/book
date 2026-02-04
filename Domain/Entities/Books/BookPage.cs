using Domain.Common;

namespace Domain.Entities.Books;

public class BookPage : BaseEntity
{
    public Guid BookId { get; set; }
    public int PageNumber { get; set; }
    public string Content { get; set; } = string.Empty;
    public int WordCount { get; set; }

    // Navigation property
    public Book Book { get; set; } = null!;
}
