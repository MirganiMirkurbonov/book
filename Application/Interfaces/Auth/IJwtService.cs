using Domain.Entities.Auth;

namespace Application.Interfaces.Auth;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    int GetRefreshTokenExpirationDays();
}
