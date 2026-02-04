using Domain.Entities.Books;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Books;

public class BookPageConfiguration : IEntityTypeConfiguration<BookPage>
{
    public void Configure(EntityTypeBuilder<BookPage> builder)
    {
        builder.ToTable("BookPages", "books");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PageNumber)
            .IsRequired();

        builder.Property(p => p.Content)
            .IsRequired();

        builder.Property(p => p.WordCount)
            .IsRequired();

        builder.HasIndex(p => p.BookId);

        builder.HasIndex(p => new { p.BookId, p.PageNumber })
            .IsUnique();
    }
}
