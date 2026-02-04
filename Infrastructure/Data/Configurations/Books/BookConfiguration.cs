using Domain.Entities.Books;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Books;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books", "books");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(b => b.OriginalFileName)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(b => b.FileFormat)
            .HasMaxLength(20)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(b => b.FileSizeBytes)
            .IsRequired();

        builder.Property(b => b.TotalPages)
            .IsRequired();

        builder.Property(b => b.TotalWordCount)
            .IsRequired();

        builder.HasIndex(b => b.UserId);

        builder.HasOne(b => b.User)
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(b => b.Pages)
            .WithOne(p => p.Book)
            .HasForeignKey(p => p.BookId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
