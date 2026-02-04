using Microsoft.AspNetCore.Http;

namespace Application.DTOs.Books;

public record BookUploadRequest(
    IFormFile File,
    string Title
);
