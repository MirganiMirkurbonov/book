using Domain.Common;

namespace Domain.Entities.Books;

public class BookImage : BaseEntity
{
    public Guid BookId { get; set; }
    public int? PageNumber { get; set; } // Null if image is not page-specific
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    public int OrderIndex { get; set; } // Order of appearance in the book

    // Navigation property
    public Book Book { get; set; } = null!;
}
