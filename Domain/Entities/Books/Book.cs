using Domain.Common;
using Domain.Entities.Auth;
using Domain.Enums;

namespace Domain.Entities.Books;

public class Book : BaseEntity
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public BookFormat FileFormat { get; set; }
    public long FileSizeBytes { get; set; }
    public int TotalPages { get; set; }
    public int TotalWordCount { get; set; }
    public int TotalImages { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<BookPage> Pages { get; set; } = new List<BookPage>();
    public ICollection<BookImage> Images { get; set; } = new List<BookImage>();
}
