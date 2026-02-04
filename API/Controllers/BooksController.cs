using System.Security.Claims;
using Application.DTOs.Books;
using Application.Services.Books;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly IValidator<BookUploadRequest> _uploadValidator;

    public BooksController(
        IBookService bookService,
        IValidator<BookUploadRequest> uploadValidator)
    {
        _bookService = bookService;
        _uploadValidator = uploadValidator;
    }

    [HttpPost]
    public async Task<IActionResult> UploadBook(IFormFile file, [FromForm] string title, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new { Error = "Invalid token" });
        }

        var request = new BookUploadRequest(file, title);
        var validationResult = await _uploadValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { Errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        var result = await _bookService.UploadBookAsync(userId.Value, file, title, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(new { Error = result.Error });
        }

        return CreatedAtAction(nameof(GetBook), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetBooks([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new { Error = "Invalid token" });
        }

        var result = await _bookService.GetUserBooksAsync(userId.Value, page, pageSize, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(new { Error = result.Error });
        }

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetBook(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new { Error = "Invalid token" });
        }

        var result = await _bookService.GetBookByIdAsync(userId.Value, id, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(new { Error = result.Error });
        }

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}/pages/{pageNumber:int}")]
    public async Task<IActionResult> GetPage(Guid id, int pageNumber, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new { Error = "Invalid token" });
        }

        var result = await _bookService.GetPageAsync(userId.Value, id, pageNumber, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(new { Error = result.Error });
        }

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}/pages")]
    public async Task<IActionResult> GetPages(Guid id, [FromQuery] int startPage = 1, [FromQuery] int endPage = 10, CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new { Error = "Invalid token" });
        }

        var result = await _bookService.GetPagesAsync(userId.Value, id, startPage, endPage, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(new { Error = result.Error });
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteBook(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new { Error = "Invalid token" });
        }

        var result = await _bookService.DeleteBookAsync(userId.Value, id, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(new { Error = result.Error });
        }

        return NoContent();
    }

    private Guid? GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return null;
        }

        return userId;
    }
}
