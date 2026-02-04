using Application.Common;
using Application.DTOs.Auth;
using Application.Interfaces.Auth;
using Domain.Entities.Auth;

namespace Application.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
        {
            return Result.Failure<AuthResponse>("A user with this email already exists");
        }

        var user = new User
        {
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        await _userRepository.CreateAsync(user, cancellationToken);

        return await GenerateAuthResponseAsync(user, cancellationToken);
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user == null)
        {
            return Result.Failure<AuthResponse>("Invalid email or password");
        }

        if (!user.IsActive)
        {
            return Result.Failure<AuthResponse>("This account has been deactivated");
        }

        if (user.PasswordHash == null)
        {
            return Result.Failure<AuthResponse>("This account uses external login. Please sign in with your external provider.");
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Result.Failure<AuthResponse>("Invalid email or password");
        }

        return await GenerateAuthResponseAsync(user, cancellationToken);
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var existingToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);

        if (existingToken == null)
        {
            return Result.Failure<AuthResponse>("Invalid refresh token");
        }

        if (!existingToken.IsActive)
        {
            return Result.Failure<AuthResponse>("Refresh token is expired or revoked");
        }

        if (!existingToken.User.IsActive)
        {
            return Result.Failure<AuthResponse>("This account has been deactivated");
        }

        existingToken.RevokedAt = DateTime.UtcNow;
        var newRefreshTokenValue = _jwtService.GenerateRefreshToken();
        existingToken.ReplacedByToken = newRefreshTokenValue;

        await _refreshTokenRepository.UpdateAsync(existingToken, cancellationToken);

        var newRefreshToken = new RefreshToken
        {
            UserId = existingToken.UserId,
            Token = newRefreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtService.GetRefreshTokenExpirationDays())
        };

        await _refreshTokenRepository.CreateAsync(newRefreshToken, cancellationToken);

        var accessToken = _jwtService.GenerateAccessToken(existingToken.User);

        return new AuthResponse(
            accessToken,
            newRefreshToken.Token,
            newRefreshToken.ExpiresAt,
            MapToUserDto(existingToken.User)
        );
    }

    public async Task<Result> LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var existingToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken, cancellationToken);

        if (existingToken == null)
        {
            return Result.Failure("Invalid refresh token");
        }

        if (existingToken.IsActive)
        {
            existingToken.RevokedAt = DateTime.UtcNow;
            await _refreshTokenRepository.UpdateAsync(existingToken, cancellationToken);
        }

        return Result.Success();
    }

    public async Task<Result<UserDto>> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (user == null)
        {
            return Result.Failure<UserDto>("User not found");
        }

        return MapToUserDto(user);
    }

    private async Task<AuthResponse> GenerateAuthResponseAsync(User user, CancellationToken cancellationToken)
    {
        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshTokenValue = _jwtService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtService.GetRefreshTokenExpirationDays())
        };

        await _refreshTokenRepository.CreateAsync(refreshToken, cancellationToken);

        return new AuthResponse(
            accessToken,
            refreshToken.Token,
            refreshToken.ExpiresAt,
            MapToUserDto(user)
        );
    }

    private static UserDto MapToUserDto(User user)
    {
        return new UserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.EmailConfirmed,
            user.CreatedAt
        );
    }
}
