namespace Application.Interfaces.Books;

public interface IImageStorage
{
    Task<StoredImageInfo> SaveImageAsync(Guid bookId, byte[] imageData, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task DeleteBookImagesAsync(Guid bookId, CancellationToken cancellationToken = default);
    string GetImageUrl(string filePath);
}

public record StoredImageInfo(string FilePath, string FileName, long FileSizeBytes);
