namespace Application.DTOs.Auth;

public record UserDto(
    Guid Id,
    string Email,
    string? FirstName,
    string? LastName,
    bool EmailConfirmed,
    DateTime CreatedAt
);
