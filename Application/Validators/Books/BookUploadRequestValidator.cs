using Application.DTOs.Books;
using FluentValidation;

namespace Application.Validators.Books;

public class BookUploadRequestValidator : AbstractValidator<BookUploadRequest>
{
    private static readonly string[] AllowedExtensions = { ".pdf", ".epub", ".txt", ".fb2" };
    private const long MaxFileSizeBytes = 50 * 1024 * 1024; // 50 MB

    public BookUploadRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(500).WithMessage("Title must not exceed 500 characters");

        RuleFor(x => x.File)
            .NotNull().WithMessage("File is required")
            .Must(file => file != null && file.Length > 0).WithMessage("File cannot be empty")
            .Must(file => file != null && file.Length <= MaxFileSizeBytes)
                .WithMessage($"File size must not exceed {MaxFileSizeBytes / (1024 * 1024)} MB")
            .Must(file => file != null && IsAllowedExtension(file.FileName))
                .WithMessage($"File type must be one of: {string.Join(", ", AllowedExtensions)}");
    }

    private static bool IsAllowedExtension(string fileName)
    {
        var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
        return !string.IsNullOrEmpty(extension) && AllowedExtensions.Contains(extension);
    }
}
